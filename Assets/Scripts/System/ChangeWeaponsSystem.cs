using UnityEngine;
using UnityEngine.UI;

public class ChangeWeaponsSystem : BaseSystem, ISystemOnStart
{
    private Button _buttonWeapons1;
    private Button _buttonWeapons2;
    private WeaponPistolet _weaponPistolet;
    private WeaponAutomat _weaponAutomat;
    private GameObject _bulletPistoletPrefab;
    private GameObject _bulletAotomatPrefab;

    public ChangeWeaponsSystem(Button buttonWeapons1, Button buttonWeapons2, GameObject bulletPistoletPrefab, GameObject bulletAotomatPrefab)
    {
        _bulletPistoletPrefab = bulletPistoletPrefab;
        _bulletAotomatPrefab = bulletAotomatPrefab;
        _buttonWeapons1 = buttonWeapons1;
        _buttonWeapons2 = buttonWeapons2;
    }

    public void Start()
    {
        _buttonWeapons1.onClick.AddListener(SetPistolet);
        _buttonWeapons2.onClick.AddListener(SetAutomat);
        _weaponPistolet = new WeaponPistolet(EntityManager, _bulletPistoletPrefab);
        _weaponAutomat = new WeaponAutomat(EntityManager, _bulletAotomatPrefab);

        EntityManager.AddComponent(GetIdPlayer(), new Weapon(_weaponPistolet));
    }

    private int GetIdPlayer()
    {
        var ePlayers = EntityManager.GetEntitiesWithComponents(typeof(Player));
        int id = 0;

        foreach (var ePlayer in ePlayers)
            id = ePlayer;

        return id;
    }

    private void SetPistolet() => EntityManager.AddComponent(GetIdPlayer(), new Weapon(_weaponPistolet));

    private void SetAutomat() => EntityManager.AddComponent(GetIdPlayer(), new Weapon(_weaponAutomat));
}
