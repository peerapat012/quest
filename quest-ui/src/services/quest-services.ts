export type Quest = {
    id: number;
    title: string;
    description: string;
    currentProgress: number;
    targetProgress: number;
    status: number;
    rewardGold: number;
}

const API_URL = 'http://localhost:5007/api/QuestContoller';

export const getQuests = async (): Promise<Quest[]> => {
    var quests = await fetch(`${API_URL}`);
    if (!quests.ok) {
        throw new Error("Failed to fetch quests");
    }
    var response = await quests.json()
    return response;
}

export const addQuestProgress = async (quest: Quest) => {
    const response = await fetch(`${API_URL}/${quest.id}`, {
        method: 'PUT',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify(quest),
    });
    return response;
};