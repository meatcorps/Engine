using Meatcorps.Engine.Ecs.Components;
using Meatcorps.Engine.Ecs.Data;
using Meatcorps.Engine.Ecs.Extensions;

namespace Meatcorps.Engine.Ecs.Services;

public class EcsInventoryService: IEcsService
{
    private readonly EcsWorld _world;
    private readonly ComponentSparseSet<EcsInventorySlot> _ecsInventorySlot;
    private readonly ComponentSparseSet<EcsInventoryItem> _ecsInventoryItemSparseSet;
    private readonly ComponentSparseSet<EcsInventoryGroup> _ecsInventoryGroupSparseSet;

    public EcsInventoryService(EcsWorld world)
    {
        _world = world;
        _ecsInventoryGroupSparseSet = world.GetSparseSet<EcsInventoryGroup>();
        _ecsInventoryItemSparseSet = world.GetSparseSet<EcsInventoryItem>();
        _ecsInventorySlot = world.GetSparseSet<EcsInventorySlot>();
    }

    private bool HasInventoryGroup(int entity)
         => _ecsInventoryGroupSparseSet.ContainsUnsafe(entity);
    private bool HasInventoryItem(int entity)
        => _ecsInventoryItemSparseSet.ContainsUnsafe(entity);
    private bool HasInventorySlot(int entity)
        => _ecsInventorySlot.ContainsUnsafe(entity);
    private ref EcsInventoryGroup GetInventoryGroup(int entity)
        => ref _ecsInventoryGroupSparseSet[entity];
    private ref EcsInventoryItem GetInventoryItem(int entity)
        => ref _ecsInventoryItemSparseSet[entity];
    private ref EcsInventorySlot GetInventorySlot(int entity)
        => ref _ecsInventorySlot[entity];

    public bool AddInventoryItem(EcsEntity group, EcsEntity item)
    {
        if (item.World.InventoryService == null || group.World.InventoryService == null)
            throw new Exception("Inventory service not found");
        
        ref var itemComponent = ref item.World.InventoryService.GetInventoryItem(item.Id);
        ref var groupComponent = ref group.World.InventoryService.GetInventoryGroup(group.Id);
        
        if ((groupComponent.CanHoldTypes & itemComponent.InventoryType) == 0)
            return false;
        
        if (groupComponent.MaxCount != 0 && group.World.TreeService.TreeCacheService.GetTreeList(group.Id).Length >= groupComponent.MaxCount)
            return false;

        var clone = group.World.TreeService.CloneRecursive(item);
        
        group.World.TreeService.AddChild(group, clone);
        return true;
    }

    public bool SwapInventoryItems(EcsEntity item1, EcsEntity item2)
    {
        var group1 = item1.World.TreeService.GetParentWithComponent(item1.Id, _ecsInventoryGroupSparseSet.Type);
        var group2 = item2.World.TreeService.GetParentWithComponent(item2.Id, _ecsInventoryGroupSparseSet.Type);
        
        if (group1 == 0 || group2 == 0)
            return false;

        if (item1.WorldId != item2.WorldId)
        {
            throw new Exception("Cannot swap items from different worlds");
        }
        
        ref var groupComponent1 = ref GetInventoryGroup(group1);
        ref var groupComponent2 = ref GetInventoryGroup(group2);
        
        ref var itemComponent1 = ref GetInventoryItem(item1.Id);
        ref var itemComponent2 = ref GetInventoryItem(item2.Id);
        
        if ((groupComponent1.CanHoldTypes & itemComponent2.InventoryType) == 0 || (groupComponent2.CanHoldTypes & itemComponent1.InventoryType) == 0)
            return false;
        
        item1.World.TreeService.AddChild(new EcsEntity(item1.WorldId, group2), item1);
        item1.World.TreeService.AddChild(new EcsEntity(item1.WorldId, group1), item2);
        
        return true;
    }

    public bool MoveInventoryItem(EcsEntity item, EcsEntity group)
    {
        if (item.WorldId != group.WorldId)
            throw new Exception("Cannot move items from different worlds");
        
        ref var groupComponent = ref GetInventoryGroup(group.Id);
        ref var itemComponent = ref GetInventoryItem(item.Id);
        
        if ((groupComponent.CanHoldTypes & itemComponent.InventoryType) == 0)
            return false;
        
        if (groupComponent.MaxCount != 0 && group.World.TreeService.TreeCacheService.GetTreeList(group.Id).Length >= groupComponent.MaxCount)
            return false;
        
        group.World.TreeService.AddChild(group, item);
        return true;
    }

    public bool RemoveInventoryItem(EcsEntity item)
    {
        if (!item.Has<EcsInventoryItem>())
            return false;
        
        item.RemoveRecursive();
        return true;
    }
    
    public bool IsGroupFull(EcsEntity group)
    {
        if (group.World.InventoryService == null)
            return true;
            
        var service = group.World.InventoryService;

        if (!service.HasInventoryGroup(group.Id))
            return true;

        ref var groupComponent = ref service.GetInventoryGroup(group.Id);
        
        if (groupComponent.MaxCount == 0)
            return false;
        
        return group.World.TreeService.TreeCacheService.GetTreeList(group.Id).Length >= groupComponent.MaxCount;
    }

    public int GetGroupCount(EcsEntity group)
    {
        if (group.World.InventoryService == null)
            return -1;
        
        if (!group.World.InventoryService.HasInventoryGroup(group.Id))
            return -1;

        return group.World.TreeService.TreeCacheService.GetTreeList(group.Id).Length;
    }
    
    public bool GetInventoryGroupSlot(ref EcsEntity mainEntity, int groupId, int slot, out EcsEntity slotEntity)
    {
        if (mainEntity.World.InventoryService == null)
        {
            slotEntity = default;
            return false;
        }
            
        var service = mainEntity.World.InventoryService;
        
        foreach (var childEntity in mainEntity.World.TreeService.TreeCacheService.GetTreeList(mainEntity.Id))
        {
            if (!service.HasInventoryGroup(childEntity) ||  
                !service.HasInventorySlot(childEntity))
                continue;
            
            ref var groupComponent = ref service.GetInventoryGroup(childEntity);
            ref var slotComponent = ref service.GetInventorySlot(childEntity);
            
            if (groupComponent.GroupId == groupId && slotComponent.SlotId == slot)
            {
                slotEntity = new EcsEntity(mainEntity.WorldId, childEntity);
                return true;
            }
        }
        slotEntity = default;
        return false;
    }
    
    public bool GetInventoryGroup(ref EcsEntity mainEntity, int groupId, out EcsEntity groupEntity)
    {
        if (mainEntity.World.InventoryService == null)
        {
            groupEntity = default;
            return false;
        }
            
        var service = mainEntity.World.InventoryService;
        
        foreach (var childEntity in mainEntity.World.TreeService.TreeCacheService.GetTreeList(mainEntity.Id))
        {
            if (!service.HasInventoryGroup(childEntity) ||  
                service.HasInventorySlot(childEntity))
                continue;
            
            ref var groupComponent = ref service.GetInventoryGroup(childEntity);
            
            if (groupComponent.GroupId == groupId)
            {
                groupEntity = new EcsEntity(mainEntity.WorldId, childEntity);
                return true;
            }
        }
        groupEntity = default;
        return false;
    }

    public ReadOnlySpan<int> GetInventoryItems(EcsEntity group)
    {
        if (group.World.InventoryService == null)
            return default;
        
        if (!group.World.InventoryService.HasInventoryGroup(group.Id))
            return default;
        
        return group.World.TreeService.TreeCacheService.GetTreeList(group.Id);
    }

    public bool HasInventoryItem(EcsEntity group, int id)
    {
        if (group.World.InventoryService == null)
            return false;
        
        var service = group.World.InventoryService;
        
        foreach (var inventoryItem in GetInventoryItems(group))
        {
            if (!service.HasInventoryItem(inventoryItem))
                continue;
            
            ref var itemComponent = ref service.GetInventoryItem(inventoryItem);
            
            if (itemComponent.ItemId == id)
                return true;
        }
        
        return false;
    }
    
    public bool GetInventoryItemOne(ref EcsEntity mainEntity, ulong type, out EcsEntity itemEntity)
    {
        if (mainEntity.World.InventoryService == null)
        {
            itemEntity = default;
            return false;
        }
            
        var service = mainEntity.World.InventoryService;
        
        foreach (var childEntity in mainEntity.World.TreeService.TreeCacheService.GetTreeList(mainEntity.Id))
        {
            if (!service.HasInventoryItem(childEntity))
                continue;
            
            ref var itemComponent = ref service.GetInventoryItem(childEntity);
            
            if ((itemComponent.InventoryType & type) != 0)
            {
                itemEntity = new EcsEntity(mainEntity.WorldId, childEntity);
                return true;
            }
        }
        itemEntity = default;
        return false;
    }
    
    
    
    public bool GetInventoryItemOne(ref EcsEntity mainEntity, int id, out EcsEntity itemEntity)
    {
        if (mainEntity.World.InventoryService == null)
        {
            itemEntity = default;
            return false;
        }
            
        var service = mainEntity.World.InventoryService;
        
        foreach (var childEntity in mainEntity.World.TreeService.TreeCacheService.GetTreeList(mainEntity.Id))
        {
            if (!service.HasInventoryItem(childEntity))
                continue;
            
            ref var itemComponent = ref service.GetInventoryItem(childEntity);
            
            if (itemComponent.ItemId == id)
            {
                itemEntity = new EcsEntity(mainEntity.WorldId, childEntity);
                return true;
            }
        }
        itemEntity = default;
        return false;
    }
    
    
}
