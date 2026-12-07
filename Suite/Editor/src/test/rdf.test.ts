import assert from "node:assert/strict"
import { readdirSync, readFileSync } from "node:fs"
import { test } from "node:test"
import * as Blockly from "blockly"
import { DataFactory, Store } from "n3"
import { isomorphic } from "rdf-isomorphic"
import dataset_ from "@rdfjs/dataset"
import type { DatasetCore, Quad, Term } from "@rdfjs/types"
import { defineBlocks } from "../blocks.ts"
import { buildSchema } from "../schema/mod.ts"
import { datasetToState, parse, quadsToTurtle, stateToQuads } from "../rdf.ts"
import { RDF } from "../vocabulary/mod.ts"
import { ManifestDataset } from "../wrapping/ManifestDataset.ts"

const read = (path: string) => readFileSync(new URL(path, import.meta.url), "utf8")
const schema = buildSchema(dataset_.dataset([...parse(read("../../../Model/Resources/vocabulary.ttl")), ...parse(read("../../shapes.ttl"))]))
const resources = new URL("../../../Model/Resources/", import.meta.url)
const files = readdirSync(resources, { recursive: true, encoding: "utf8" })
    .map(path => path.replaceAll("\\", "/"))
    .filter(path => path.endsWith(".ttl") && path !== "vocabulary.ttl")
    .map(path => path.slice(0, -".ttl".length))
    .sort()
const large = "touchstone/conditional_requests/if_none_match"
const load = (file: string) => parse(read(`../../../Model/Resources/${file}.ttl`))

function rootOf(dataset: DatasetCore) {
    return new ManifestDataset(dataset, DataFactory).root as unknown as Term
}

const indexed = (dataset: DatasetCore) => new Store([...dataset])

function reachable(dataset: DatasetCore, root: Term) {
    dataset = indexed(dataset)
    const result: Quad[] = []
    const seen = new Set<string>()
    const queue = [root]
    for (let node = queue.shift(); node; node = queue.shift()) {
        const key = node.termType + node.value
        if (seen.has(key)) {
            continue
        }
        seen.add(key)
        for (const q of dataset.match(node)) {
            result.push(q)
            if (q.object.termType !== "Literal") {
                queue.push(q.object)
            }
        }
    }
    return result
}

function sharesNodes(quads: Quad[]) {
    const incoming = new Set<string>()
    return quads.some(q => {
        if (q.object.termType !== "BlankNode") {
            return false
        }
        const known = incoming.has(q.object.value)
        incoming.add(q.object.value)
        return known
    })
}

function tree(dataset: DatasetCore, node: Term): unknown {
    return expand(indexed(dataset), node)
}

function expand(dataset: DatasetCore, node: Term): unknown {
    if (node.termType === "Literal") {
        return `"${node.value}"^^${node.datatype.value}`
    }
    if (node.termType === "NamedNode" && node.value === RDF.nil) {
        return []
    }
    const properties = new Map<string, unknown[]>()
    for (const q of dataset.match(node)) {
        properties.set(q.predicate.value, [...(properties.get(q.predicate.value) ?? []), expand(dataset, q.object)])
    }
    if (properties.has(RDF.first)) {
        const list: unknown[] = []
        for (let current: Term | undefined = node; current && !(current.termType === "NamedNode" && current.value === RDF.nil); ) {
            list.push(expand(dataset, [...dataset.match(current, DataFactory.namedNode(RDF.first))][0].object))
            current = [...dataset.match(current, DataFactory.namedNode(RDF.rest))][0]?.object
        }
        return list
    }
    const sorted = [...properties].map(([predicate, values]) => [predicate, values.map(value => JSON.stringify(value)).sort().map(value => JSON.parse(value))] as const)
    return { ...(node.termType === "NamedNode" && { "@id": node.value }), ...Object.fromEntries(sorted.sort(([a], [b]) => a.localeCompare(b))) }
}

function roundTrip(file: string) {
    const dataset = load(file)
    const root = rootOf(dataset)
    const original = reachable(dataset, root)
    const generated = dataset_.dataset(stateToQuads(datasetToState(dataset, schema), schema))
    return { dataset, root, original, generated }
}

for (const file of files) {
    test(`round trip ${file}`, () => {
        const { dataset, root, original, generated } = roundTrip(file)
        const shared = sharesNodes(original)
        const strict = !shared && isomorphic(original, [...generated])
        if (!shared) {
            assert.ok(strict)
        }
        console.log(`${file}: ${original.length} triples, strictly isomorphic: ${strict}, shared nodes: ${shared}`)
        assert.equal(JSON.stringify(tree(generated, rootOf(generated)), null, 1), JSON.stringify(tree(dataset, root), null, 1))
    })
}

test("turtle round trip", () => {
    const { original, generated } = roundTrip("new")
    assert.ok(isomorphic(original, [...parse(quadsToTurtle([...generated]))]))
})

test(`turtle round trip ${large}`, () => {
    const { generated } = roundTrip(large)
    const turtle = quadsToTurtle([...generated])
    const parsed = dataset_.dataset([...parse(turtle)])
    assert.equal(JSON.stringify(tree(parsed, rootOf(parsed))), JSON.stringify(tree(generated, rootOf(generated))))
    assert.ok(turtle.includes("["))
})

test(`headless workspace round trip ${large}`, () => {
    const dataset = load(large)
    const expected = tree(dataset, rootOf(dataset))
    defineBlocks(schema)
    const workspace = new Blockly.Workspace()
    Blockly.serialization.workspaces.load(datasetToState(dataset, schema), workspace)
    const saved = Blockly.serialization.workspaces.save(workspace)
    const generated = dataset_.dataset(stateToQuads(saved, schema))
    assert.deepEqual(tree(generated, rootOf(generated)), expected)
    workspace.dispose()
})
