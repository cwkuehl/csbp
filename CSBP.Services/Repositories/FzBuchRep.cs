// <copyright file="FzBuchRep.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.Services.Repositories;

using System;
using System.Collections.Generic;
using System.Linq;
using BlazorSpa.Base;
using BlazorSpa.Base.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Repository class for table FZ_Buch.
/// </summary>
public partial class FzBuchRep
{
#pragma warning disable CA1822

  /// <summary>
  /// Gets a list of books.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="auuid">Affected author ID.</param>
  /// <param name="seuid">Affected series ID.</param>
  /// <param name="bouid">Affected book ID.</param>
  /// <param name="search">Affected search string.</param>
  /// <param name="no">Affected serial number.</param>
  /// <param name="max">Maximal amount of records.</param>
  /// <param name="descseries">Sorting descending by serial number.</param>
  /// <returns>List of books.</returns>
  public List<FzBuch> GetList(ServiceDaten daten, TableReadModel rm, string auuid, string seuid = null, string bouid = null,
    string search = null, int no = 0, int max = 0, bool descseries = false)
  {
    var db = GetDb(daten);
    search = search.TrimNull() ?? rm?.Search;
    var l = db.FZ_Buch.AsNoTracking().Where(a => a.Mandant_Nr == daten.MandantNr);
    if (!string.IsNullOrEmpty(bouid))
      l = l.Where(a => a.Uid == bouid);
    if (!string.IsNullOrEmpty(auuid))
      l = l.Where(a => a.Autor_Uid == auuid);
    if (!string.IsNullOrEmpty(seuid))
      l = l.Where(a => a.Serie_Uid == seuid);
    if (CsbpBase.IsLike(search))
      l = l.Where(a => EF.Functions.Like(a.Titel, search) || EF.Functions.Like(a.Untertitel, search));
    if (no > 0)
      l = l.Where(a => a.Seriennummer == no);
    var l0 = l.Join(db.FZ_Buchautor.AsNoTracking().Where(a => a.Mandant_Nr == daten.MandantNr),
      a => a.Autor_Uid, b => b.Uid, (a, b) => new { book = a, author = b });
    var l1 = l0.Join(db.FZ_Buchserie.AsNoTracking().Where(a => a.Mandant_Nr == daten.MandantNr),
      a => a.book.Serie_Uid, b => b.Uid, (a, b) => new { a.book, a.author, series = b });
    var l2 = l1.Join(db.FZ_Buchstatus.AsNoTracking().Where(a => a.Mandant_Nr == daten.MandantNr),
      a => a.book.Uid, b => b.Buch_Uid, (a, b) => new { a.book, a.author, a.series, state = b });
    var l3 = descseries ? l2.OrderByDescending(a => a.book.Serie_Uid).ThenByDescending(a => a.book.Seriennummer)
      : l2.OrderByDescending(a => a.state.Lesedatum).ThenByDescending(a => a.book.Serie_Uid).ThenByDescending(a => a.book.Seriennummer);
    var l4 = l3.Take(max <= 0 ? int.MaxValue : max).ToList()
      .Select(a =>
      {
        a.book.AuthorName = a.author.Name;
        a.book.AuthorFirstName = a.author.Vorname;
        a.book.SeriesName = a.series.Name;
        a.book.StatePossession = a.state.Ist_Besitz;
        a.book.StateRead = a.state.Lesedatum;
        a.book.StateHeard = a.state.Hoerdatum;
        return a.book;
      });
    l = l4.AsQueryable();
    if (rm != null && !string.IsNullOrEmpty(rm.SortColumn))
    {
      if (rm.NoPaging)
      {
        var lx1 = SortList(l, rm.SortColumn);
        return lx1.ToList();
      }
      else
      {
        var anz = l.Count();
        rm.PageCount = rm.RowsPerPage == 0 ? 1 : (int)Math.Ceiling(anz / (decimal)(rm.RowsPerPage ?? 0));
        rm.Essence = Resources.M.M1040(anz);
        var lx1 = SortList(l, rm.SortColumn);
        var page = Math.Max(1, rm.SelectedPage ?? 1) - 1;
        var rowsPerPage = Math.Max(1, rm.RowsPerPage ?? 1);
        var lx2 = lx1.Skip(page * rowsPerPage).Take(rowsPerPage).ToList();
        return lx2.ToList();
      }
    }
    return l4.ToList();
  }

  /// <summary>
  /// Gets number of books or pages.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="lnr">Affected language number.</param>
  /// <param name="suid">Affected series ID.</param>
  /// <param name="suidne">Not affected series ID.</param>
  /// <param name="createdle">Affected max. creation date.</param>
  /// <param name="readle">Affected max. read date.</param>
  /// <param name="heardle">Affected max. heard date.</param>
  /// <param name="pages">Sum of pages or number of books are returned.</param>
  /// <returns>Number of books or sum of pages.</returns>
  public int Count(ServiceDaten daten, int lnr, string suid = null, string suidne = null,
    DateTime? createdle = null, DateTime? readle = null, DateTime? heardle = null, bool pages = false)
  {
    var db = GetDb(daten);
    var l = db.FZ_Buch.AsNoTracking().Where(a => a.Mandant_Nr == daten.MandantNr);
    if (lnr >= 0)
      l = l.Where(a => a.Sprache_Nr == lnr);
    if (!string.IsNullOrEmpty(suid))
      l = l.Where(a => a.Serie_Uid == suid);
    if (!string.IsNullOrEmpty(suidne))
      l = l.Where(a => a.Serie_Uid != suidne);
    if (createdle.HasValue)
      l = l.Where(a => a.Angelegt_Am <= createdle.Value);
    var ls = db.FZ_Buchstatus.AsNoTracking().Where(a => a.Mandant_Nr == daten.MandantNr);
    if (readle.HasValue)
      ls = ls.Where(a => a.Lesedatum <= readle.Value);
    if (heardle.HasValue)
      ls = ls.Where(a => a.Hoerdatum <= heardle.Value);
    l = l.Join(ls, a => new { a.Uid }, b => new { Uid = b.Buch_Uid }, (a, b) => a);
    var c = pages ? l.Sum(a => a.Seiten) : l.Count();
    return c;
  }

#pragma warning restore CA1822
}
