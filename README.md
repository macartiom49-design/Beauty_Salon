# Beauty Salon

Aplicație Windows Forms (C#, .NET Framework 4.8) pentru gestionarea unui salon de frumusețe, cu bază de date MySQL.

## Funcționalități
- **Autentificare cu roluri**
  - **Administrator**: se conectează cu utilizator și parolă și are acces complet (adaugă, modifică, șterge).
  - **Vizitator**: intră fără cont și poate doar să vadă datele.
- **Dashboard** cu numele și logo-ul salonului, cei mai noi specialiști, serviciile oferite, ultimele review-uri și un meniu lateral spre toate formularele.
- Gestionare: clienți, servicii, specialiști, programări, plăți, review-uri, informații salon.
- Căutare în fiecare tabel și validarea datelor introduse.

## Pornire
1. MySQL rulează local cu baza de date `Beauty`.
   Copiază `Beauty_Salon/conexiune.exemplu.config` ca `Beauty_Salon/conexiune.config` și scrie parola ta MySQL.
   Fișierul `conexiune.config` nu se urcă pe GitHub, ca parola să rămână privată.
2. Deschide `Beauty_Salon.sln` în Visual Studio și pornește proiectul (pachetele NuGet se restaurează automat).
3. La prima pornire se creează automat tabelul `Utilizator` cu contul implicit:
   - utilizator: `admin`
   - parolă: `admin123`

Parolele se păstrează în baza de date ca hash SHA-256.

## Imagini
Fotografiile din `Beauty_Salon/Imagini` sunt de pe [Unsplash](https://unsplash.com) (licență Unsplash, utilizare gratuită).
