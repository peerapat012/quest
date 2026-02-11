import { addQuestProgress, type Quest } from "../services/quest-services";

function QuestCard({ quest }: { quest: Quest }) {

    const progressPercentage = (quest.currentProgress / quest.targetProgress) * 100;

    const isClaimable = quest.currentProgress >= quest.targetProgress;
    const isAddProgressDisabled = quest.currentProgress >= quest.targetProgress;

    const getStatus = (progress: number) => {
        if (progress >= quest.targetProgress) {
            return 1;
        } else {
            return 0
        }
    };

    const handleAddProgress = async () => {
        if (isAddProgressDisabled) return;
        const newProgress = quest.currentProgress + 1;
        const updatedQuest: Quest = {
            id: quest.id,
            title: quest.title,
            description: quest.description,
            currentProgress: newProgress,
            targetProgress: quest.targetProgress,
            status: getStatus(newProgress),
            rewardGold: quest.rewardGold,
        }
        await addQuestProgress(updatedQuest);

        window.location.reload();
    };

    const handleClaimReward = () => {
        // Simulate claiming reward (in a real app, this would call an API)
        console.log("Claiming reward for quest:", quest.id);
    };

    return (
        <>
            <div className="quest-card">
                <div className="quest-header">
                    <div className="quest-title">
                        <h4><i className="fas fa-sword"></i> {quest.title}</h4>
                        <span className="quest-difficulty difficulty-hard">Hard</span>
                    </div>
                </div>
                <p className="quest-description">
                    {quest.description}
                </p>
                <div className="quest-progress">
                    <div className="progress">
                        <div className="progress-bar" style={{ width: `${progressPercentage}%` }}></div>
                    </div>
                    <div className="progress-text">Progress: {progressPercentage.toFixed(0)}% ({quest.currentProgress}/{quest.targetProgress} objectives completed)</div>
                </div>
                <div className="quest-reward">
                    <i className="fas fa-coins"></i>
                    <span className="reward-text">Reward: {quest.rewardGold} Gold</span>
                </div>
                <div className="quest-actions">
                    <button className="btn-progress" disabled={isAddProgressDisabled} onClick={handleAddProgress}>
                        <i className="fas fa-plus-circle"></i> Add Progress
                    </button>
                    <button className="btn-claim" disabled={!isClaimable} onClick={handleClaimReward}>
                        <i className="fas fa-gift"></i> Claim Reward
                    </button>
                </div>
            </div>
        </>
    )
}

export default QuestCard;