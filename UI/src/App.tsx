import { useEffect, useState } from "react";

interface Game {
  id: number;
  title: string;
  platform: string;
  status: string;
}

function App() {
  const [games, setGames] = useState<Game[]>([]);

  useEffect(() =>{
    fetch('http://localhost:7443/api/games?page=1&pageSize=5')
    .then(response => {
      if (!response.ok)throw new Error('Network response was not ok');
      return response.json();
    })
    .then(result => {
      setGames(result.data);
    })
    .catch(error => console.error('Error fetching games:', error))
  }, []);

  return (
    <div style={{ padding: '20px', fontFamily: "sans-serif"}}>
      <h1>Backlog Slayer</h1>
      <ul>
        {games.map(game => (
          <li key={game.id}>
            <strong>{game.title}</strong> - {game.platform}({game.status})
          </li>
        ))}
      </ul>
    </div>
  )
}

export default App