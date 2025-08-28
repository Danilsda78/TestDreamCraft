using UnityEngine;
using UnityEngine.UI;

public class ChangeWeaponsSystem : ISystemOnStart
{
    private EntityManager _entityManager;
    private Button _buttonWeapons1;
    private Button _buttonWeapons2;
    private WeaponPistolet _weaponPistolet;
    private WeaponAutomat _weaponAutomat;


    public ChangeWeaponsSystem(EntityManager entityManager, Button buttonWeapons1, Button buttonWeapons2, GameObject bulletPrefab)
    {
        _entityManager = entityManager;
        buttonWeapons1.onClick.AddListener(SetPistolet);
        buttonWeapons2.onClick.AddListener(SetAutomat);

        _buttonWeapons1 = buttonWeapons1;
        _buttonWeapons2 = buttonWeapons2;
        _weaponPistolet = new WeaponPistolet(entityManager, bulletPrefab);
        _weaponAutomat = new WeaponAutomat(entityManager, bulletPrefab);
    }

    public void Start()
    {
        _entityManager.AddComponent(GetIdPlayer(), new Weapon(_weaponPistolet));
    }

    private int GetIdPlayer()
    {
        var ePlayers = _entityManager.GetEntitiesWithComponents(typeof(Player));
        int id = 0;

        foreach (var ePlayer in ePlayers)
            id = ePlayer;

        return id;
    }

    private void SetPistolet() => _entityManager.AddComponent(GetIdPlayer(), new Weapon(_weaponPistolet));

    private void SetAutomat() => _entityManager.AddComponent(GetIdPlayer(), new Weapon(_weaponAutomat));
}
