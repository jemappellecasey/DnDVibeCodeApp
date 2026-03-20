export interface ClassLevel {
  id: number
  classId: number
  level: number
  class: { id: number; name: string }
}

export interface Character {
  id: number
  name: string
  level: number
  proficiencyBonus: number
  maxHP: number
  currentHP: number
  tempHP: number
  ac: number
  spellAttackBonus?: number
  spellSaveDC?: number
  strength?: number
  dexterity?: number
  constitution?: number
  intelligence?: number
  wisdom?: number
  charisma?: number
  classLevels?: ClassLevel[]
  species?: { id: number; name: string }
  background?: { id: number; name: string }
  alignment?: { id: number; name: string }
}
