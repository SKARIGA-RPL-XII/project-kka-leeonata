using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleManagerProg : MonoBehaviour
{
    // HP Player & Enemy
    public int playerHP = 100;
    public int enemyHP = 50;

    // UI Text
    public TextMeshProUGUI playerHPText;
    public TextMeshProUGUI enemyHPText;

    // UI Buttons
    public Button attackButton;
    public Button skill1Button;
    public Button skill2Button;

    // Turn flag
    private bool playerTurn = true;

    void Start()
    {
        UpdateUI();

        // Assign button click events
        attackButton.onClick.AddListener(PlayerAttack);
        skill1Button.onClick.AddListener(PlayerSkill1);
        skill2Button.onClick.AddListener(PlayerSkill2);
    }

    void UpdateUI()
    {
        playerHPText.text = "Player HP: " + playerHP;
        enemyHPText.text = "Enemy HP: " + enemyHP;
    }

    // Basic Attack
    void PlayerAttack()
    {
        if (!playerTurn) return;

        int damage = Random.Range(10, 21); // Damage 10-20
        enemyHP -= damage;
        Debug.Log("Player attacks for " + damage);

        EndPlayerTurn();
    }

    // Skill 1: Stronger Attack
    void PlayerSkill1()
    {
        if (!playerTurn) return;

        int damage = Random.Range(15, 31); // Damage 15-30
        enemyHP -= damage;
        Debug.Log("Player uses Skill 1 for " + damage);

        EndPlayerTurn();
    }

    // Skill 2: Heal
    void PlayerSkill2()
    {
        if (!playerTurn) return;

        int heal = Random.Range(15, 21); // Heal 15-20
        playerHP += heal;
        Debug.Log("Player uses Skill 2 and heals " + heal);

        EndPlayerTurn();
    }

    // End player turn and start enemy turn
    void EndPlayerTurn()
    {
        // Clamp HP
        if (enemyHP < 0) enemyHP = 0;
        if (playerHP < 0) playerHP = 0;

        UpdateUI();

        // Check defeat
        if (enemyHP <= 0)
        {
            Debug.Log("Enemy Defeated!");
            return;
        }

        playerTurn = false;
        Invoke("EnemyTurn", 1f); // Delay 1 detik
    }

    void EnemyTurn()
    {
        int damage = Random.Range(5, 16); // Enemy attack 5-15
        playerHP -= damage;
        Debug.Log("Enemy attacks for " + damage);

        // Clamp HP
        if (playerHP < 0) playerHP = 0;

        UpdateUI();

        if (playerHP <= 0)
        {
            Debug.Log("Player Defeated!");
            return;
        }

        playerTurn = true;
    }
}
