using System.Collections.Generic;
using System;

public class PooledItem<T>
{
    public T Item;
    public bool IsUsed;
}

public class GenericFixedSizeObjectPool<T> where T : class
{
    protected readonly List<PooledItem<T>> pooledItems = new();
    protected int poolSize;
    protected int nextIndex;

    public void Initialize(int size)
    {
        poolSize = size;
        pooledItems.Clear();
        nextIndex = 0;

        for (int i = 0; i < poolSize; i++)
        {
            T item = CreateItem();
            pooledItems.Add(new PooledItem<T>
            {
                Item = item,
                IsUsed = false
            });
        }
    }

    public T GetItem()
    {
        for (int i = 0; i < poolSize; i++)
        {
            int index = (nextIndex + i) % poolSize;
            var pooledItem = pooledItems[index];

            if (!pooledItem.IsUsed)
            {
                pooledItem.IsUsed = true;
                nextIndex = (index + 1) % poolSize;
                return pooledItem.Item;
            }
        }

        return pooledItems[nextIndex].Item;
    }

    public void ReturnItem(T item)
    {
        var pooledItem = pooledItems.Find(p => ReferenceEquals(p.Item, item));
        if (pooledItem != null)
            pooledItem.IsUsed = false;
    }

    protected virtual T CreateItem()
    {
        throw new NotImplementedException();
    }
}