using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using UnityEngine;

public class PlayerUpgrade : MonoBehaviour
{
    public static event Action OnPlayerUpgradeEvent;

    [Header("Config")]
    [SerializeField] private PlayerStats stats;

    [Header("Settings")]
    [SerializeField] private UpgradeSettings[] settings;

    private void UpgardePlayer(int UpgradeIndex)
    {
        stats.BaseDamage += settings[UpgradeIndex].DamageUpgarde;
        stats.TotalDamage += settings[UpgradeIndex].DamageUpgarde;
        stats.MaxHealth += settings[UpgradeIndex].HealthUpgrade;
        stats.Health = stats.MaxHealth;
        stats.MaxMana += settings[UpgradeIndex].ManaUpgrade;
        stats.Mana = stats.MaxMana;
        stats.CriticalChance += settings[UpgradeIndex].CChanceUpgrade;
        stats.CriticalDamage += settings[UpgradeIndex].CDamageUpgarde;
    }

    private void AttributeCallback(AttributeType attributeType)
    {
        if (stats.AttributePoints == 0) return;
        switch (attributeType)
        {
            case AttributeType.Strength:
                UpgardePlayer(0);
                stats.Strength++;
                break;
            case AttributeType.Dexterity:
                UpgardePlayer(1);
                stats.Dexterity++;
                break;
            case AttributeType.Intelligence:
                UpgardePlayer(2);
                stats.Intelligence++;
                break;
            default:
                break;
        }
        stats.AttributePoints--;
        OnPlayerUpgradeEvent?.Invoke();
    }

    private void OnEnable()
    {
        AttributeButton.OnAttributeSelectedEvent += AttributeCallback;
    }

    private void OnDisable()
    {
        AttributeButton.OnAttributeSelectedEvent -= AttributeCallback;
    }
}

[Serializable]
public class UpgradeSettings
{
    public string Name;

    [Header("Values")]
    public float DamageUpgarde;
    public float HealthUpgrade;
    public float ManaUpgrade;
    public float CChanceUpgrade;
    public float CDamageUpgarde;
}
