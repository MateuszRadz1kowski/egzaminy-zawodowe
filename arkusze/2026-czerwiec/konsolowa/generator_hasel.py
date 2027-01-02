import random

male_litery = "abcdefghijklmnopqrstuvwxyz"
duze_litery = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"
znaki_diaktryczne = "ąęłńóśżźĄĘŁŃÓŚŻŹ"
cyfry = "0123456789"
znaki_specjalne = "!@#$%^&*()_+"
losowy_typ_znaku = ["male","male","male","duze","duze","duze", "diaktryczne","diaktryczne","cyfry","cyfry","specjalne","specjalne"]

# nazwa funkcji: wygeneruj_haslo
# opis funkcji: funkcja generuje losowe haslo zgodnie z wymaganiami
# parametry: tablica losowy_typ_znaku - tablica odpowiadajaca za poprawne ilosci danego typu znaku np: 3 male, 2 diaktryczne itp
# zwracany typ i opis: haslo - zwracane jest 12 znakowe haslo ze znakami zgodnymi z wymaganiami
# autor: 00000000
def wygeneruj_haslo(losowy_typ_znaku):
  haslo = ""
  for _ in range(12):
    wylosowany_typ_znaku = random.choice(losowy_typ_znaku)
    match wylosowany_typ_znaku:
      case "male": 
        haslo+=random.choice(male_litery)
        losowy_typ_znaku.remove("male")
      case "duze":
        haslo+=random.choice(duze_litery)
        losowy_typ_znaku.remove("duze")
      case "diaktryczne":
        haslo+=random.choice(znaki_diaktryczne)
        losowy_typ_znaku.remove("diaktryczne")
      case "cyfry":
        haslo+=random.choice(cyfry)
        losowy_typ_znaku.remove("cyfry")
      case "specjalne":
        haslo+=random.choice(znaki_specjalne)
        losowy_typ_znaku.remove("specjalne")
  losowy_typ_znaku = ["male","male","male","duze","duze","duze", "diaktryczne","diaktryczne","cyfry","cyfry","specjalne","specjalne"]
  return haslo

for i in range(5):
  print(f"Haslo nr: {i+1} -- {wygeneruj_haslo(losowy_typ_znaku=["male","male","male","duze","duze","duze", "diaktryczne","diaktryczne","cyfry","cyfry","specjalne","specjalne"])}")