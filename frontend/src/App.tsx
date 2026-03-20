import { useState, useEffect } from 'react'
import CharacterTable from './components/CharacterTable'
import type { Character } from './types/Character'
import './App.css'

const API_BASE = 'http://localhost:5102'

function App() {
  const [characters, setCharacters] = useState<Character[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    fetch(`${API_BASE}/api/characters`)
      .then((res) => {
        if (!res.ok) throw new Error(res.statusText)
        return res.json()
      })
      .then((data) => {
        setCharacters(data)
        setError(null)
      })
      .catch((err) => setError(err.message))
      .finally(() => setLoading(false))
  }, [])

  return (
    <main className="app">
      <h1>D&D Characters</h1>
      <CharacterTable characters={characters} loading={loading} error={error} />
    </main>
  )
}

export default App
