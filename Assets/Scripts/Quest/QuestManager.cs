using UnityEngine;

public class QuestManager: Singleton<QuestManager>
{
    [Header("Quests")]
    [SerializeField] private Quest[] quests;

    [Header("NPC Quest Panel")]
    [SerializeField] private QuestCardNPC questCardNpcPrefab;
    [SerializeField] private Transform npcPanelContainer;

    [Header("Player Quest Panel")]
    [SerializeField] private QuestCardPlayer questCardPlayerPrefab;
    [SerializeField] private Transform playerQuestContainer;

    private void Start()
    {
        LoadQuestIntroNPCPanle();
    }

    public void AcceptQuest(Quest quest)
    {
        QuestCard playerCard = Instantiate(questCardPlayerPrefab, playerQuestContainer);
        playerCard.ConfigQuestUI(quest);
    }

    private Quest QuestExists(string qeuestID)
    {
        foreach (Quest quest in quests)
        {
            if(quest.ID == qeuestID)
            {
                return quest;
            }

        }
        return null;
    }

    public void AddProgress(string questID, int amount)
    {
        Quest questToUpdate = QuestExists(questID);
        if (questToUpdate == null) return;
        if (questToUpdate.QuestAccepted)
        {
            questToUpdate.AddProgress(amount);
        }
    }

    private void LoadQuestIntroNPCPanle()
    {
        for (int i = 0; i < quests.Length; i++)
        {
            QuestCard npcCard = Instantiate(questCardNpcPrefab, npcPanelContainer);
            npcCard.ConfigQuestUI(quests[i]);
        }
    }

    private void OnEnable()
    {
        for (int i = 0; i < quests.Length; i++)
        {
            quests[i].ResetQuest();
        }
    }
}