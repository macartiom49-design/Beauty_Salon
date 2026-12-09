using System;
using System.Net.Mail;

namespace Beauty_Salon
{
    // Validari folosite in mai multe formulare (clienti, specialisti, informatii salon).
    // Fiecare metoda returneaza textul erorii sau "" daca valoarea este corecta.
    public static class Validare
    {
        public static string Telefon(string telefon)
        {
            if (telefon == "")
            {
                return "Telefonul este obligatoriu!\n";
            }

            string errors = "";
            int nrCifre = 0;

            for (int i = 0; i < telefon.Length; i++)
            {
                if (Char.IsDigit(telefon[i]))
                {
                    nrCifre++;
                }
                else if (telefon[i] != '+' && telefon[i] != ' ' &&
                         telefon[i] != '-' && telefon[i] != '(' &&
                         telefon[i] != ')')
                {
                    errors += "Telefonul contine caractere nepermise!\n";
                    break;
                }
            }

            if (nrCifre < 7 || nrCifre > 15)
            {
                errors += "Telefonul trebuie sa contina intre 7 si 15 cifre!\n";
            }

            return errors;
        }

        public static string Email(string email, bool obligatoriu)
        {
            if (email == "")
            {
                return obligatoriu ? "Emailul este obligatoriu!\n" : "";
            }

            try
            {
                MailAddress verificare = new MailAddress(email);

                if (verificare.Address != email || !email.Contains("."))
                {
                    return "Emailul nu este valid!\n";
                }
            }
            catch
            {
                return "Emailul nu este valid!\n";
            }

            return "";
        }

        // Numele trebuie sa aiba minimum 2 caractere si sa contina doar litere, spatii sau cratime
        public static string Nume(string valoare, string camp)
        {
            if (valoare.Length < 2)
            {
                return camp + " trebuie sa contina minimum 2 caractere!\n";
            }

            foreach (char c in valoare)
            {
                if (!Char.IsLetter(c) && c != ' ' && c != '-')
                {
                    return camp + " poate contine doar litere, spatii si cratime!\n";
                }
            }

            return "";
        }
    }
}
