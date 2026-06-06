from pdfminer.high_level import extract_text
from pathlib import Path

def main():
    pdf_path = Path(r"d:/azuredevopsAPI/Implementation Document.pdf")
    out_path = Path(r"d:/azuredevopsAPI/Implementation Document.txt")
    if not pdf_path.exists():
        print(f"PDF not found: {pdf_path}")
        return
    text = extract_text(str(pdf_path))
    out_path.write_text(text, encoding="utf-8")
    print(f"Wrote extracted text to: {out_path}")

if __name__ == '__main__':
    main()
