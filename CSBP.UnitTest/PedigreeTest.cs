// <copyright file="PedigreeTest.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.UnitTest;

using BlazorSpa.Base;
using CSBP.Services.Pedigree;
using Xunit;

/// <summary>
/// Class for testing pedigree functions.
/// </summary>
public class PedigreeTest
{
  /// <summary>Test of pedigree time data.</summary>
  [Fact]
  public void PedigreeTimeData()
  {
    Ptd("01.02.2026", false, 1, 2, 2026, 0, 0, 0, "EXAC");
    Ptd("um 01.02.2026", false, 1, 2, 2026, 0, 0, 0, "ABT");
    Ptd("nach 01.02.2026", false, 1, 2, 2026, 0, 0, 0, "AFT");
    Ptd("vor 01.02.2026", false, 1, 2, 2026, 0, 0, 0, "BEF");
    Ptd("01.02.2026 oder 03.04.2027", false, 1, 2, 2026, 3, 4, 2027, "OR");
    Ptd("01.02.2026 - 03.04.2027", false, 1, 2, 2026, 3, 4, 2027, "BET");
    Ptd("xxx 01.02.2026", true, 1, 2, 2026, 0, 0, 0, "XXX");

    Ptd("01 Feb 2026", false, 1, 2, 2026, 0, 0, 0, "EXAC", true);
    Ptd("ABT 01 Feb 2026", false, 1, 2, 2026, 0, 0, 0, "ABT", true);
    Ptd("AFT 01 Feb 2026", false, 1, 2, 2026, 0, 0, 0, "AFT", true);
    Ptd("BEF 01 Feb 2026", false, 1, 2, 2026, 0, 0, 0, "BEF", true);
    Ptd("01 Feb 2026 OR 03 Apr 2027", false, 1, 2, 2026, 3, 4, 2027, "OR", true);
    Ptd("BET 01 Feb 2026 AND 03 Apr 2027", false, 1, 2, 2026, 3, 4, 2027, "BET", true);
    Ptd("xxx 01.02.2026", true, 1, 2, 2026, 0, 0, 0, "XXX", true);
  }

  private void Ptd(string expected, bool withtext, int tag1, int monat1, int jahr1, int tag2, int monat2, int jahr2, string typ, bool gedcom = false)
  {
    var d = new PedigreeTimeData(new PedigreeDate(tag1, monat1, jahr1), new PedigreeDate(tag2, monat2, jahr2), typ);
    if (!withtext)
    {
      Assert.Equal(expected, d.Deparse(gedcom));
    }
    var d2 = new PedigreeTimeData();
    Assert.Equal(withtext, d2.Parse(expected, gedcom));
    Assert.Equal(tag1, d2.Date1.Tag);
    Assert.Equal(monat1, d2.Date1.Monat);
    Assert.Equal(jahr1, d2.Date1.Jahr);
    Assert.Equal(tag2, d2.Date2.Tag);
    Assert.Equal(monat2, d2.Date2.Monat);
    Assert.Equal(jahr2, d2.Date2.Jahr);
  }
}
