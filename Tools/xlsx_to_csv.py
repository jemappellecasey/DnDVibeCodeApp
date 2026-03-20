"""
Convert each sheet of an Excel (.xlsx) file into its own CSV file.
CSVs are placed in a folder named after the xlsx file (without extension).
"""

import re
import sys
from pathlib import Path

import pandas as pd


def sanitize_filename(name: str) -> str:
    """Remove or replace characters invalid in filenames."""
    return re.sub(r'[<>:"/\\|?*]', "_", name).strip() or "sheet"


def xlsx_to_csv(xlsx_path: str | Path) -> None:
    """
    Convert each sheet of an Excel file to a CSV in a folder named after the xlsx.
    """
    xlsx_path = Path(xlsx_path).resolve()
    if not xlsx_path.exists():
        raise FileNotFoundError(f"Excel file not found: {xlsx_path}")
    if xlsx_path.suffix.lower() != ".xlsx":
        raise ValueError(f"Expected .xlsx file, got: {xlsx_path.suffix}")

    # Folder name = xlsx filename without extension
    folder_name = xlsx_path.stem
    output_dir = xlsx_path.parent / folder_name
    output_dir.mkdir(parents=True, exist_ok=True)

    # Read all sheets
    excel_file = pd.ExcelFile(xlsx_path)

    for sheet_name in excel_file.sheet_names:
        df = pd.read_excel(excel_file, sheet_name=sheet_name)
        safe_name = sanitize_filename(sheet_name)
        csv_path = output_dir / f"{safe_name}.csv"
        df.to_csv(csv_path, index=False, encoding="utf-8")
        print(f"  -> {csv_path.name}")

    print(f"\nDone. Saved {len(excel_file.sheet_names)} CSV(s) to: {output_dir}")


def main():
    if len(sys.argv) < 2:
        default = Path(__file__).parent.parent / "Resources" / "DndAppDBInProgress.xlsx"
        print(f"Usage: python xlsx_to_csv.py <path_to.xlsx>")
        print(f"\nUsing default: {default}\n")
        xlsx_path = default
    else:
        xlsx_path = sys.argv[1]

    xlsx_to_csv(xlsx_path)


if __name__ == "__main__":
    main()
