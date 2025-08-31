using UnityEngine;
using UnityEngine.EventSystems;

public class ShootSystem : BaseSystem, ISystemOnUpdate
{
    public void Update()
    {
        var entityes = EntityManager.GetEntitiesWithComponents(typeof(Player));
        var isStop = true;

        foreach (var entity in entityes)
            isStop = false;

        if (isStop)
            return;

        if (Input.GetMouseButton(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            IWeapon weapon = EntityManager.GetComponent<Weapon>(GetIdPlayer()).Value;
            weapon.Shoot();
        }
    }

    private int GetIdPlayer()
    {
        var ePlayers = EntityManager.GetEntitiesWithComponents(typeof(Player));
        int id = 0;

        foreach (var ePlayer in ePlayers)
            id = ePlayer;

        return id;
    }
}