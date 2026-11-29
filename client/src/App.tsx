import { Route, Routes } from "react-router";
import HomeScreen from "./screens/HomeScreen";
import GameScreen from "./screens/GameScreen";
import JoinScreen from "./screens/JoinScreen";
import PlayScreen from "./screens/PlayScreen";

export default function App() {
  return (
    <Routes>
      <Route path="/" element={<HomeScreen />} />
      <Route path="/games/:gameId" element={<GameScreen />} /> {/* TV */}
      <Route path="/join/:gameId" element={<JoinScreen />} /> {/* phone | enter a name */}
      <Route path="/play/:gameId" element={<PlayScreen />} /> {/* phone | play the game */}
      
      <Route path="*" element={<p>Error 404: Page not found.</p>} /> {/* anything else */}
    </Routes>
  );
}