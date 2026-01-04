using UnityEngine;
using UnityEngine.Pool;

public class PrefabLifeTime : MonoBehaviour
{
    public float LifeTime;

    private float currrentLifeTime;
    private IObjectPool<PrefabLifeTime> pool;
    private bool sleep = true;

    public void SetPool(IObjectPool<PrefabLifeTime> pool)
    {
        this.pool = pool;
    }
    public virtual void SetUp()
    {
        sleep = false;
        currrentLifeTime = LifeTime;
    }

    protected virtual void Update()
    {
        if (sleep)
        {
            return;
        }
        DeCreaseLifetime();
    }

    protected virtual void DeCreaseLifetime()
    {
        currrentLifeTime -= Time.deltaTime;
        if (currrentLifeTime <= 0)
        {
            sleep = true;
            pool.Release(this);
        }
    }
}