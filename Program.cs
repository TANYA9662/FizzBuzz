using System;

namespace FizzBuzz;

class Program
{
  static void Main()
  {
    // Läser antal kandidater och antal svar.
    string[] firstLine = Console.ReadLine().Split(' ');

    int n = int.Parse(firstLine[0]);
    int m = int.Parse(firstLine[1]);

    int maxCorrect = -1;
    int bestCandidate = 1;

    // Går igenom alla kandidater.
    for (int i = 1; i <= n; i++)
    {
      string[] answers = Console.ReadLine().Split(' ');
      int correct = 0;

      // Kontrollerar varje svar.
      for (int j = 1; j <= m; j++)
      {
        string expected;

        // Bestämmer det korrekta svaret.
        if (j % 15 == 0)
          expected = "fizzbuzz";
        else if (j % 3 == 0)
          expected = "fizz";
        else if (j % 5 == 0)
          expected = "buzz";
        else
          expected = j.ToString();

        // Jämför kandidatens svar med det korrekta svaret.
        if (answers[j - 1] == expected)
          correct++;
      }

      // Jämför kandidatens resultat med det bästa resultatet.
      if (correct > maxCorrect ||
          (correct == maxCorrect && i < bestCandidate))
      {
        maxCorrect = correct;
        bestCandidate = i;
      }
    }

    // Skriver ut numret på den bästa kandidaten.
    Console.WriteLine(bestCandidate);
  }
}



//Uppgiften handlar om att jämföra svar från flera kandidater.

//Vi får veta hur många kandidater vi har och hur många svar varje kandidat har.

//Programmet kontrollerar alla svar, räknar hur många rätt varje kandidat har och skriver sedan ut numret på kandidaten som har flest rätta svar.

//Om två kandidater har lika många rätt väljer programmet kandidaten med lägst nummer.