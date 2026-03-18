import { BrowserRouter, Routes, Route } from 'react-router-dom';
import { Home } from './pages/Home';
import { SeveredFloor } from './pages/SeveredFloor';
import { Leaderboard } from './pages/Leaderboard';
import { SessionView } from './pages/SessionView';
import './App.css';

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/deliberate" element={<SeveredFloor />} />
        <Route path="/leaderboard" element={<Leaderboard />} />
        <Route path="/session/:sessionId" element={<SessionView />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
