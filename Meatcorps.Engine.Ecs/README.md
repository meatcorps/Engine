# Meatcorps.Engine.ECS

# TreeECS

**A hybrid sparse set + signature-based ECS for C# with zero allocation and provider-driven queries**

---

## What Makes TreeECS Different?

TreeECS is not just another Entity Component System. It introduces several unique architectural patterns that set it apart:

### 🎯 Provider Pipeline Architecture
Any source of entity IDs can be plugged into any query. Spatial grids become **primary iterators** (not post-filters), reducing checks by 600x in typical game scenarios.

### ⚡ Zero Allocation Runtime
Every hot path uses `ArrayPool`, `InlineArray`, `ReadOnlySpan`, and struct callbacks. After warmup: **0 bytes allocated**, **0 GC pressure**.

### 🌳 Built-in Tree Hierarchy
Doubly-linked sibling chains with O(1) insert/remove. Recursive iterators with zero allocation. Clone entire hierarchies with automatic pointer remapping.

### 🔄 Cross-Entity Lookup Optimization
Unlike archetype-based systems where cross-entity lookups require expensive archetype walks, TreeECS provides O(1) sparse set lookups for **any entity, any component**.

### 📦 Pre-Filtered Signature Sets
Get archetype-like query performance without paying the archetype migration cost. Components stay in place; signature caches update via events.

---

## Quick Example

```csharp
// Create a world
var world = EcsWorld.CreateOrGet(0, initialSize: 100_000);

// Create entities
var player = world.CreateEntity(
    new Position { X = 0, Y = 0 },
    new Velocity { X = 5, Y = 0 },
    new Health { Current = 100, Max = 100 }
);

// Add a child entity (tree hierarchy)
var weapon = world.CreateEntity(new Weapon { Damage = 25 });
player.AddChild(weapon);

// Query entities
world.CreateQuery<Position, Velocity>()
    .Query((ref entity, ref position, ref velocity) =>
    {
        position.X += velocity.X;
        position.Y += velocity.Y;
    });

// Use command buffer for deferred operations
world.CommandBuffer.CreateEntity(
    new Position { X = 100, Y = 100 },
    new Enemy { Type = EnemyType.Fighter }
);
world.CommandBuffer.Flush();

// Iterate tree hierarchy (zero allocation)
foreach (var childId in player.GetChildren())
{
    Console.WriteLine($"Child: {childId}");
}
```

---

## Core Features

| Feature | Description |
|---------|-------------|
| **Sparse Sets** | Dense component storage with O(1) lookup via sparse index |
| **Multi-World** | Up to 16 independent worlds with cross-world cloning support |
| **Provider Pipeline** | `IEntityProvider` interface — spatial grids, filters, any ID source |
| **Signature Filtering** | Pre-cached component signatures for instant exclusion queries |
| **Tree Hierarchy** | Parent-child relationships with recursive iterators |
| **Command Buffer** | Deferred entity creation/destruction with guaranteed ordering |
| **Entity Cloning** | Deep copy entities with all components (0 allocation after warmup) |
| **Code Generation** | Template-based generation for queries, packs, and signatures |
| **Zero GC** | `ArrayPool` backing, `InlineArray` for flags, struct callbacks everywhere |

---

## When to Use TreeECS

TreeECS is ideal for:

- **Game engines** where spatial queries dominate (2D/3D games)
- **Simulations** with frequent cross-entity lookups (AI, pathfinding)
- **Performance-critical applications** requiring zero GC pressure
- **Hierarchical data** (scene graphs, UI trees, skeletal animation)
- **Multi-world scenarios** (game world + prefabs + UI + debug views)

---

## Philosophy

TreeECS is built from **first principles** for game engine performance:

1. **Spatial locality matters** — make grid queries primary, not filters
2. **Zero allocation is achievable** — use `ArrayPool`, `Span`, and structs
3. **Cross-entity lookups are common** — sparse sets win over archetypes
4. **Migration is expensive** — cache signatures, not entities
5. **Events enable reactive updates** — let systems respond to changes
6. **Code generation beats reflection** — generate at build time, not runtime

---

## License

MIT License — built by Dennis Steffen for Neurocorps.

---

*TreeECS — validated against assembly output and BenchmarkDotNet*