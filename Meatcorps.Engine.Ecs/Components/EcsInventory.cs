namespace Meatcorps.Engine.Ecs.Components;

public struct EcsInventoryGroup
{
    public int GroupId;
    public ulong CanHoldTypes;
    public int MaxCount;
    
    public EcsInventoryGroup(int groupId, ulong canHoldTypes, int maxCount)
    {
        GroupId = groupId;
        CanHoldTypes = canHoldTypes;
        MaxCount = maxCount;
    }
}

public struct EcsInventoryItem
{
    public int ItemId;
    public ulong InventoryType;
    
    public EcsInventoryItem(int itemId, ulong inventoryType)
    {
        ItemId = itemId;
        InventoryType = inventoryType;
    }
}

public struct EcsInventorySlot
{
    public int SlotId;
    
    public EcsInventorySlot(int slotId)
    {
        SlotId = slotId;
    }
}
