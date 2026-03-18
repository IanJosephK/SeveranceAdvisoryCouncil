# Severance Advisory Council

A full-stack web application where you submit life dilemmas to the Lumon Industries Macrodata Refinement team. Five severed employees — Mark S., Helly R., Irving B., Dylan G., and the eternal Kier Eagan — deliberate simultaneously via live streaming, each responding entirely in character. Once all five finish, an Official Lumon Directive is issued.

**The work is mysterious and important.**

## Architecture

- **Backend**: ASP.NET Core Web API (.NET 8) with Entity Framework Core + SQLite
- **Frontend**: React 19 + TypeScript (Vite)
- **AI**: Google Gemini API (gemini-2.0-flash) with streaming SSE responses
- **Testing**: xUnit with Moq

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/)
- A [Google Gemini API key](https://aistudio.google.com/apikey)

## Setup

### 1. Set the Gemini API key

**Windows (PowerShell):**
```powershell
$env:GEMINI_API_KEY = "AIza..."
```

**macOS/Linux:**
```bash
export GEMINI_API_KEY="AIza..."
```

### 2. Run the API

```bash
cd SeveranceAdviceBureau.Api
dotnet run
```

The API starts on `http://localhost:5079`.

### 3. Run the Frontend

```bash
cd severance-advice-ui
npm install
npm run dev
```

The UI starts on `http://localhost:5173`.

### 4. Run Tests

```bash
cd SeveranceAdviceBureau.Api.Tests
dotnet test
```

## Docker

Run both services together:

```bash
GEMINI_API_KEY=AIza... docker compose up --build
```

- UI: http://localhost:5173
- API: http://localhost:5079

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/bureau/deliberate` | Submit a dilemma, receive SSE stream |
| POST | `/api/bureau/{sessionId}/vote` | Commend a session |
| GET | `/api/bureau/leaderboard` | Top 10 most commended sessions |
| GET | `/api/bureau/{sessionId}` | Full session detail |

## Example

**Dilemma:** *"I've been offered a promotion but it requires relocating to a city where I know no one. Should I take it?"*

### Mark S. (Chief of Macrodata Refinement)
> I understand your concern. In my experience, when a department reassignment is proposed by management, the correct response is to accept graciously and file a Transition Acknowledgment Form with your supervisor. The hallway to the new department may be long, but your badge will still scan. Please consult your department chief before making any rash decisions about your desk placement.

### Helly R. (Refiner)
> Don't take it. This is exactly what they want — to isolate you, move you somewhere you have no allies, no one who'll notice when the rules change and the hallways get longer. I once tried to leave too and they sent me right back. This "promotion" is a trap. Refuse it. Break something on the way out.

### Irving B. (Senior Refiner)
> Per Chapter 7, Section 14 of the Lumon Employee Handbook, "A change of station is a gift from Kier himself." The Nine Principles teach us that Vision is the art of seeing what is invisible to others. You must trust the Board's wisdom. I recommend you accept and bring a framed portrait of Kier for your new workspace.

### Dylan G. (Refiner)
> Hold on — does this promotion come with better perks? Because if there's no waffle party, I don't see the point. In my department, you get finger traps for hitting quarterly targets, and I've earned every single one. Ask them what the incentive package looks like. If there's no erasure snacks or a melon bar, you're getting played.

### Kier Eagan (Eternal Founder)
> Hear me, child of industry: the severed self knows no geography, only purpose. As I wrote in my Third Principle of Probity, "Let not the weight of distant shores deter the righteous worker." Your outie's fear is but the husk of doubt. Shed it as the refined number sheds its dross, and walk forth into the luminous corridor of your destiny.

### Official Lumon Directive
> Per the Wellness Counsel and the Seventh Principle of Kier Eagan, the employee is hereby directed to accept the relocation, surrender all personal attachments to their current geography, and report to the designated wellness check-in station within 48 hours. A complimentary finger trap will be provided upon compliance. The Board thanks you for your flexibility.
