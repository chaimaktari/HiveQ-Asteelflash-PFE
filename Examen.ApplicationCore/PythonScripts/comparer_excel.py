import sys
import pandas as pd

try:
    sys.stdout.reconfigure(encoding='utf-8')
    sys.stderr.reconfigure(encoding='utf-8')
except AttributeError:
    pass

def charger_fichier(path):
    try:
        return pd.read_excel(path, dtype=str)
    except Exception as e:
        sys.stderr.write(f"❌ Erreur de lecture fichier : {path} → {e}\n")
        sys.exit(1)

def normaliser_nom(nom):
    return nom.strip().lower().replace(" ", "").replace(".", "")

def detecter_type(df):
    noms = [normaliser_nom(col) for col in df.columns]
    if "ref" in noms and "partnumber" in noms:
        return "PRG"
    if "bomrefdes" in noms and "number" in noms:
        return "PLM"
    return None

def obtenir_colonne(df, nom_recherche):
    for col in df.columns:
        if normaliser_nom(col) == normaliser_nom(nom_recherche):
            return col
    return None

def nettoyer_colonne(df, col):
    return df[col].dropna().astype(str).str.upper().str.split(',').explode().str.strip().str.replace(" ", "")

def filtrer_skip(df, col_part, col_ref):
    mask_skip = df[col_part].str.lower().str.contains("skip", na=False)
    skip_refs = df.loc[mask_skip, col_ref].dropna().astype(str).str.upper().str.split(',').explode().str.strip().str.replace(" ", "").unique()
    skip_set = set(skip_refs)
    return df[df[col_ref].apply(lambda x: not skip_set.intersection(str(x).upper().replace(" ", "").split(",")))]

def formater_affichage_erreurs(manque_prg_part, manque_plm_part, manque_prg_ref, manque_plm_ref):
    lignes = []

    if manque_plm_part:
        lignes.append("📦 Les Number manquants dans PRG (présents dans PLM uniquement) :")
        lignes += [f"  - {val}" for val in sorted(manque_plm_part)]

    if manque_prg_part:
        lignes.append("\n📦 Les Part Number manquants dans PLM (présents dans PRG uniquement) :")
        lignes += [f"  - {val}" for val in sorted(manque_prg_part)]

    if manque_plm_ref:
        lignes.append("\n🔧 Les BOM.Ref Des manquants dans PRG (présents dans PLM uniquement) :")
        lignes += [f"  - {val}" for val in sorted(manque_plm_ref)]

    if manque_prg_ref:
        lignes.append("\n🔧 Les Ref. manquants dans PLM (présents dans PRG uniquement) :")
        lignes += [f"  - {val}" for val in sorted(manque_prg_ref)]

    return "\n".join(lignes)

def afficher_colonne_test(df_plm, col_test_plm, col_part_plm):
    print("\n🧪 Interprétation des valeurs de la colonne 'Test' :")
    for _, row in df_plm.iterrows():
        val_test = str(row.get(col_test_plm, "")).lower().strip()
        part_number = str(row.get(col_part_plm, "")).strip()
        if not part_number:
            continue
        if any(x in val_test for x in ["pl", "polarite", "pol"]):
            test = "PL"
        elif any(x in val_test for x in ["val", "valeur"]):
            test = "VAL"
        elif any(x in val_test for x in ["ras", "rien a signaler"]):
            test = "RAS"
        else:
            test = "RAS"
        print(f" ▶ {part_number} → {test}")

def main(fichier1, fichier2):
    df1 = charger_fichier(fichier1)
    df2 = charger_fichier(fichier2)

    type1 = detecter_type(df1)
    type2 = detecter_type(df2)

    if type1 == type2 or None in (type1, type2):
        sys.stderr.write("❌ Impossible d'identifier clairement les fichiers PRG et PLM.\n")
        sys.exit(1)

    df_prg, df_plm = (df1, df2) if type1 == "PRG" else (df2, df1)

    col_ref_prg = obtenir_colonne(df_prg, "Ref.")
    col_part_prg = obtenir_colonne(df_prg, "Part Number")
    col_ref_plm = obtenir_colonne(df_plm, "BOM.Ref Des")
    col_part_plm = obtenir_colonne(df_plm, "Number")
    col_level_plm = obtenir_colonne(df_plm, "Level")
    col_test_plm = obtenir_colonne(df_plm, "Test")

    if None in (col_part_prg, col_part_plm):
        sys.stderr.write("❌ Colonnes 'Part Number' ou 'Number' manquantes.\n")
        sys.exit(1)

    if col_ref_prg:
        df_prg = filtrer_skip(df_prg, col_part_prg, col_ref_prg)
    if col_ref_plm:
        df_plm = filtrer_skip(df_plm, col_part_plm, col_ref_plm)

    parts_prg = set(nettoyer_colonne(df_prg, col_part_prg))
    if col_level_plm:
        df_plm = df_plm[df_plm[col_level_plm].astype(str).str.strip() != "0"]
    parts_plm = set(nettoyer_colonne(df_plm, col_part_plm))

    refs_prg = set(nettoyer_colonne(df_prg, col_ref_prg)) if col_ref_prg else set()
    refs_plm = set(nettoyer_colonne(df_plm, col_ref_plm)) if col_ref_plm else set()

    erreurs = parts_prg != parts_plm or refs_prg != refs_plm

    if col_test_plm:
        afficher_colonne_test(df_plm, col_test_plm, col_part_plm)

    if erreurs:
        message = formater_affichage_erreurs(
            parts_prg - parts_plm,
            parts_plm - parts_prg,
            refs_prg - refs_plm,
            refs_plm - refs_prg
        )
        sys.stderr.write("❌ Validation échouée :\n" + message + "\n")
        sys.exit(1)
    else:
        print("✅ Tous les éléments sont conformes entre PRG et PLM.")
        sys.exit(0)

if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.stderr.write("Usage: python comparer_excel.py fichierPRG.xlsx fichierPLM.xlsx\n")
        sys.exit(1)
    main(sys.argv[1], sys.argv[2])