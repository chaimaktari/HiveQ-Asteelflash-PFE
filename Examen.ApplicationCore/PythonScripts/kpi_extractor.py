import sys 
import pandas as pd
import json

def kpi_extractor(path_excel: str) -> dict:
    df = pd.read_excel(path_excel, sheet_name="KSmart", header=None)

    def clean_float(val):
        try:
            return float(str(val).replace('%', '').replace(',', '.').strip())
        except:
            return 0.0

    def clean_int(val):
        try:
            return int(str(val).replace(',', '').strip())
        except:
            return 0

    # 🔹 Extraire les valeurs
    cartes_produites = clean_int(df.iloc[7, 13])
    cartes_controlees = clean_int(df.iloc[7, 13])  # (à modifier si autre cellule à viser)
    cartes_en_defaut = clean_int(df.iloc[10, 13])
    fpy = clean_float(df.iloc[8, 14])
    yield_val = clean_float(df.iloc[8, 13])

    # 🔍 Recherche dynamique du PPM composant (FPMO)
    ppm_composant = 0
    for i in range(3, 13):  # lignes 4 à 13
        for j in range(11, 20):  # colonnes L à T
            if str(df.iloc[i, j]).strip().upper() == "FPMO":
                ppm_composant = clean_int(df.iloc[i, j + 1])
                break
        if ppm_composant:
            break

    # 🔹 Calcul PPM = (NG / Produites) * 10^6
    ppm_calcule = int((cartes_en_defaut / cartes_produites) * 1_000_000) if cartes_produites else 0

    result = {
        "Nombre de cartes produites": cartes_produites,
        "Nombre de cartes controlees": cartes_controlees,
        "Nombre de cartes en defaut": cartes_en_defaut,
        "ppm composant": ppm_composant,
        "FPY": fpy,
        "Yield": yield_val,
        "ppm": ppm_calcule
    }

    return result


if __name__ == "__main__":
    if len(sys.argv) < 2:
        print("❌ Chemin du fichier Excel manquant", file=sys.stderr)
        sys.exit(1)

    chemin = sys.argv[1]

    try:
        kpi = kpi_extractor(chemin)
        print(json.dumps(kpi, ensure_ascii=False, indent=2))
    except Exception as e:
        print(f"❌ Erreur : {e}", file=sys.stderr)
        sys.exit(1)
