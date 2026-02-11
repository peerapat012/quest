import { useEffect, useRef, useState } from 'react'
import './App.css'
import PlayerSection from './components/PlayerSection'
import QuestCard from './components/QuestCard'
import { getQuests, type Quest } from './services/quest-services';

function App() {
  const [quests, setQuests] = useState<Quest[]>([]);

  const listRef = useRef<HTMLDivElement>(null);
  const scrollPos = useRef(0);

  const LoadQuest = async () => {
    if (listRef.current) {
      scrollPos.current = listRef.current.scrollTop;
    }
    const data = await getQuests();
    setQuests(data);
    console.log(data);

  }

  useEffect(() => {
    LoadQuest();
    if (listRef.current) {
      listRef.current.scrollTop = scrollPos.current;
    }
  }, []);
  return (
    <>
      <div className="container" ref={listRef}>
        <PlayerSection />

        <div className="quest-section">
          <div className="section-header">
            <h3><i className="fas fa-scroll"></i> Active Quests</h3>
            <button className="add-quest-btn">
              <i className="fas fa-plus"></i> New Quest
            </button>
          </div>
          {quests.map((quest) => {
            return <QuestCard key={quest.id} quest={quest} />;
          })}
        </div>
      </div>
    </>
  )
}

export default App
