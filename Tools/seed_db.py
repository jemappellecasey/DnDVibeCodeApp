"""
Standalone CSV-to-DB seed utility for DnD reference data.

Reads from Resources/DndAppDBInProgress/*.csv and populates the SQLite database.
Uses the same logic as DnDAPI.Data.SeedData - run this if you need to re-seed
without starting the API, or to import CSVs into a different database.

Usage:
    python seed_db.py [path_to_DnDApp.sqlite]

If no path given, uses ../DnDApp.sqlite relative to this script.
Requires: pandas, openpyxl (already in Tools/requirements.txt)
"""

import csv
import os
import sqlite3
import sys
from pathlib import Path

# Paths
TOOLS_DIR = Path(__file__).resolve().parent
PROJECT_ROOT = TOOLS_DIR.parent
CSV_DIR = PROJECT_ROOT / "Resources" / "DndAppDBInProgress"
DEFAULT_DB = PROJECT_ROOT / "DnDApp.sqlite"


def get_db_path():
    if len(sys.argv) > 1:
        return Path(sys.argv[1]).resolve()
    return DEFAULT_DB


def seed_alignments(conn):
    conn.execute("DELETE FROM Alignments")
    file = CSV_DIR / "Allignment.csv"
    if not file.exists():
        return
    with open(file, encoding="utf-8") as f:
        reader = csv.DictReader(f)
        for i, row in enumerate(reader, 1):
            name = (row.get("AlignmentName") or "").strip()
            if not name:
                continue
            conn.execute(
                "INSERT INTO Alignments (Id, Name, Description, Example) VALUES (?, ?, ?, ?)",
                (i, name, row.get("AllignmentDescription", ""), row.get("AllignmentExample", "")),
            )
    conn.commit()
    print(f"  Alignments: {i} rows")


def main():
    db_path = get_db_path()
    if not db_path.exists():
        print(f"Database not found: {db_path}")
        print("Run the DnDAPI first to create and migrate the database.")
        sys.exit(1)
    if not CSV_DIR.exists():
        print(f"CSV directory not found: {CSV_DIR}")
        sys.exit(1)

    print(f"Seeding from {CSV_DIR} into {db_path}")
    conn = sqlite3.connect(db_path)
    seed_alignments(conn)
    # Add more table seeds as needed - the main seeding runs in the C# SeedData on API startup
    conn.close()
    print("Done. For full seed, start the DnDAPI - it runs SeedData.SeedAsync on empty DB.")


if __name__ == "__main__":
    main()
