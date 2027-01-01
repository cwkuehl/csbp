// <copyright file="SbFamilieRep.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.Services.Repositories;

using System.Collections.Generic;
using System.Linq;
using BlazorSpa.Base.Models;
using CSBP.Services.Apis.Enums;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using CSBP.Services.Pedigree;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Repository class for table SB_Familie.
/// </summary>
public partial class SbFamilieRep
{
#pragma warning disable CA1822

  /// <summary>
  /// Gets a list of families.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="uid">Affected family uid.</param>
  /// <param name="muid">Affected father uid.</param>
  /// <param name="fuid">Affected mother uid.</param>
  /// <param name="personuid">Affected father or mother uid.</param>
  /// <param name="uidne">Not affected family uid.</param>
  /// <param name="status2">Affected Status2.</param>
  /// <param name="status3">Affected Status3.</param>
  /// <returns>List of families.</returns>
  public List<SbFamilie> GetList(ServiceDaten daten, TableReadModel rm = null, string uid = null, string muid = null, string fuid = null,
    string personuid = null, string uidne = null, int? status2 = null, int? status3 = null)
  {
    var mandantnr = daten.MandantNr;
    var search = rm?.Search;
    var db = GetDb(daten);
    var l0 = db.SB_Familie.AsNoTracking().Where(a => a.Mandant_Nr == mandantnr);
    if (!string.IsNullOrEmpty(uid))
      l0 = l0.Where(a => a.Uid == uid);
    if (!string.IsNullOrEmpty(uidne))
      l0 = l0.Where(a => a.Uid != uidne);
    if (!string.IsNullOrEmpty(muid))
      l0 = l0.Where(a => a.Mann_Uid == muid);
    if (!string.IsNullOrEmpty(fuid))
      l0 = l0.Where(a => a.Frau_Uid == fuid);
    if (!string.IsNullOrEmpty(personuid))
      l0 = l0.Where(a => a.Mann_Uid == personuid || a.Frau_Uid == personuid);
    if (status2.HasValue)
      l0 = l0.Where(a => a.Status2 == status2.Value);
    if (status3.HasValue)
      l0 = l0.Where(a => a.Status3 == status3.Value);
    var marriage = GedcomEventEnum.MARRIAGE.ToString();
    var l = l0.GroupJoin(db.SB_Ereignis.Where(a => a.Mandant_Nr == mandantnr && a.Typ == marriage),
      a => new { a.Uid }, b => new { Uid = b.Familie_Uid }, (a, b) => new { family = a, marriage = b })
      .SelectMany(ab => ab.marriage.DefaultIfEmpty(), (a, b) => new { a.family, marriage = b })
      .GroupJoin(db.SB_Person.Where(a => a.Mandant_Nr == mandantnr),
      a => new { Uid = a.family.Mann_Uid }, b => new { b.Uid }, (a, b) => new { a.family, a.marriage, father = b })
      .SelectMany(ab => ab.father.DefaultIfEmpty(), (a, b) => new { a.family, a.marriage, father = b })
      .GroupJoin(db.SB_Person.Where(a => a.Mandant_Nr == mandantnr),
      a => new { Uid = a.family.Frau_Uid }, b => new { b.Uid }, (a, b) => new { a.family, a.marriage, a.father, mother = b })
      .SelectMany(ab => ab.mother.DefaultIfEmpty(), (a, b) => new { a.family, a.marriage, a.father, mother = b })
      .ToList()
      .Select(a =>
      {
        if (a.marriage != null)
        {
          a.family.Marriagedate = new PedigreeTimeData(a.marriage).Deparse();
          a.family.Marriageplace = a.marriage.Ort;
          a.family.Marriagememo = a.marriage.Bemerkung;
        }
        if (a.father != null)
          a.family.Father = a.father;
        if (a.mother != null)
          a.family.Mother = a.mother;
        return a.family;
      });
    var ls = CsbpBase.IsLike(search);
    if (ls)
    {
      // l = l.Where(a => EF.Functions.Like(a.FatherName, search) || EF.Functions.Like(a.MotherName, search));
      var ll = new List<SbFamilie>();
      foreach (var a in l)
      {
        if (!ls || Like(a.FatherName, search) || Like(a.MotherName, search))
          ll.Add(a);
      }
      l = ll;
    }
    if (rm != null && !string.IsNullOrEmpty(rm.SortColumn))
    {
      if (rm.NoPaging)
      {
        var l1 = SortList(l.AsQueryable(), rm.SortColumn);
        return l1.ToList();
      }
      else
      {
        var anz = l.Count();
        rm.PageCount = rm.RowsPerPage == 0 ? 1 : (int)Math.Ceiling(anz / (decimal)(rm.RowsPerPage ?? 0));
        rm.Essence = Resources.M.M1040(anz);
        var l1 = rm.SortColumn.StartsWith(nameof(SbFamilie.FatherName))
          ? (rm.SortColumn.EndsWith("-")
            ? l.AsEnumerable().OrderByDescending(a => a.Father?.Geburtsname).ThenByDescending(a => a.Father?.Vorname).ThenByDescending(a => a.Father?.Uid)
            : l.AsEnumerable().OrderBy(a => a.Father?.Geburtsname).ThenBy(a => a.Father?.Vorname).ThenBy(a => a.Father?.Uid))
          : rm.SortColumn.StartsWith(nameof(SbFamilie.MotherName))
          ? (rm.SortColumn.EndsWith("-")
            ? l.AsEnumerable().OrderByDescending(a => a.Mother?.Geburtsname).ThenByDescending(a => a.Mother?.Vorname).ThenByDescending(a => a.Mother?.Uid)
            : l.AsEnumerable().OrderBy(a => a.Mother?.Geburtsname).ThenBy(a => a.Mother?.Vorname).ThenBy(a => a.Mother?.Uid))
          : SortList(l.AsQueryable(), rm.SortColumn).AsEnumerable();
        var page = Math.Max(1, rm.SelectedPage ?? 1) - 1;
        var rowsPerPage = Math.Max(1, rm.RowsPerPage ?? 1);
        var l2 = l1.Skip(page * rowsPerPage).Take(rowsPerPage).ToList();
        return l2;
      }
    }
    return l.OrderBy(a => a.Father?.Geburtsname).ThenBy(a => a.Father?.Vorname)
      .ThenBy(a => a.Mother?.Geburtsname).ThenBy(a => a.Mother?.Vorname).ToList();
  }

  /// <summary>
  /// Updates for column Status2.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="state2">Affected value for column Status2.</param>
  /// <returns>Number of updates.</returns>
  public int UpdateStatus2(ServiceDaten daten, int state2)
  {
    var db = GetDb(daten);
    var l = db.SB_Familie.Where(a => a.Mandant_Nr == daten.MandantNr && a.Status2 != state2);
    var anzahl = 0;
    foreach (var e in l.ToList())
    {
      e.Status2 = state2;
      //// Update(daten, e);
      anzahl++;
    }
    return anzahl;
  }

  /// <summary>
  /// Updates for column Status2.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="state2">Affected value for column Status2.</param>
  /// <returns>Number of updates.</returns>
  public int UpdateParentStatus2(ServiceDaten daten, int state2)
  {
    var db = GetDb(daten);
    var l = db.SB_Familie.Where(a => a.Mandant_Nr == daten.MandantNr && a.Status2 != state2)
      .GroupJoin(db.SB_Person.Where(a => a.Mandant_Nr == daten.MandantNr),
      a => new { Uid = a.Mann_Uid }, b => new { b.Uid }, (a, b) => new { family = a, father = b })
      .SelectMany(ab => ab.father.DefaultIfEmpty(), (a, b) => new { a.family, father = b })
      .GroupJoin(db.SB_Person.Where(a => a.Mandant_Nr == daten.MandantNr),
      a => new { Uid = a.family.Frau_Uid }, b => new { b.Uid }, (a, b) => new { a.family, a.father, mother = b })
      .SelectMany(ab => ab.mother.DefaultIfEmpty(), (a, b) => new { a.family, a.father, mother = b })
      .Where(a => a.father.Status2 == state2 || a.mother.Status2 == state2).Select(a => a.family);
    var anzahl = 0;
    foreach (var e in l.ToList())
    {
      e.Status2 = state2;
      //// Update(daten, e);
      anzahl++;
    }
    return anzahl;
  }

#pragma warning restore CA1822
}
