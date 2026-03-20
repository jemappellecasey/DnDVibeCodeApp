import type { Character } from '../types/Character'

interface CharacterTableProps {
  characters: Character[]
  loading: boolean
  error: string | null
}

export default function CharacterTable({ characters, loading, error }: CharacterTableProps) {
  if (loading) return <p>Loading characters...</p>
  if (error) return <p className="error">Error: {error}</p>
  if (characters.length === 0) return <p>No characters found.</p>

  return (
    <table>
      <thead>
        <tr>
          <th>Name</th>
          <th>Class</th>
          <th>Level</th>
          <th>AC</th>
          <th>HP</th>
        </tr>
      </thead>
      <tbody>
        {characters.map((c) => (
          <tr key={c.id}>
            <td>{c.name}</td>
            <td>
              {c.classLevels?.map((cl) => `${cl.class.name} ${cl.level}`).join(' / ') ?? '-'}
            </td>
            <td>{c.level}</td>
            <td>{c.ac}</td>
            <td>{c.currentHP}/{c.maxHP}</td>
          </tr>
        ))}
      </tbody>
    </table>
  )
}
