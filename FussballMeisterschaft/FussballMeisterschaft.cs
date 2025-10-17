/*--------------------------------------------------------------
 *				HTBLA-Leonding / Class: 1xHIF
 *--------------------------------------------------------------
 *              Musterlösung-HA
 *--------------------------------------------------------------
 * Description: FussballMeisterschaft
 *--------------------------------------------------------------
 */

namespace FussballMeisterschaft;

using System;
using System.Globalization;
using System.IO;
using System.Text;

using Core;

public class FussballMeisterschaft
{
    static void Main(string[] args)
    {
        Console.WriteLine("Fussball-Meisterschaft");
        Console.WriteLine("=====================");

        string fileName = "Games.csv";

        if (args.Length >= 1)
        {
            fileName = args[0];
        }

        //TODO Read the games from the file
        //TODO Print the teams
    }

    private enum CsvColumnsIdx
    {
        RoundColIdx = 0,
        DateColIdx,
        HomeTeamsColIdx,
        GuestTeamsColIdx,
        ScoreColIdx,
        HalfTimeScoreColIdx,
    }
}
