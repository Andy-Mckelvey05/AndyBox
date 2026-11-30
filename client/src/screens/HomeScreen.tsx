import { useNavigate } from "react-router";
import { games } from "../games/registry";

export default function HomeScreen() {
  const navigate = useNavigate();

  return (
    <div className="shell">
      <main>
        <h1 className="wordmark">
          Andy<span>Box</span>
        </h1>
        <div className="game-list">
          {games.map((game) => (
            <button key={game.id} className="game-card" onClick={() => navigate(`/games/${game.id}`)}>
              <img src={game.logo} alt="" width={96} height={96} />
              <strong>{game.name}</strong>
              <span>{game.description}</span>
            </button>
          ))}
        </div>
      </main>
    </div>
  );
}