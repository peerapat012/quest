function PlayerSection() {
    return (
        <>
            <div className="page-header">
                <h1><i className="fas fa-dragon"></i> Quest Manager</h1>
                <p>Embark on epic adventures and claim your rewards</p>
            </div>

            <div className="player-stats">
                <div className="player-info">
                    <div className="player-avatar">
                        <i className="fas fa-user-ninja"></i>
                    </div>
                    <div className="player-details">
                        <h2>Shadow Warrior</h2>
                        <p className="player-level"><i className="fas fa-star"></i> Level 42 Adventurer</p>
                    </div>
                </div>

                <div className="stats-grid">
                    <div className="stat-card">
                        <div className="stat-icon">
                            <i className="fas fa-trophy"></i>
                        </div>
                        <div className="stat-value">15</div>
                        <div className="stat-label">Quests Completed</div>
                    </div>

                    <div className="stat-card">
                        <div className="stat-icon">
                            <i className="fas fa-coins"></i>
                        </div>
                        <div className="stat-value">8,450</div>
                        <div className="stat-label">Total Gold</div>
                    </div>

                    <div className="stat-card">
                        <div className="stat-icon">
                            <i className="fas fa-fire"></i>
                        </div>
                        <div className="stat-value">7</div>
                        <div className="stat-label">Active Quests</div>
                    </div>
                </div>
            </div>
        </>
    )
}
export default PlayerSection;