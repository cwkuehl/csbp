// <copyright file="HhEreignisRep.cs" company="cwkuehl.de">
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
/// Repository class for table HH_Ereignis.
/// </summary>
public partial class HhEreignisRep
{
#pragma warning disable CA1822

  /// <summary>
  /// Gets list of events.
  /// </summary>
  /// <returns>List of events.</returns>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="auid">Affected account ID.</param>
  /// <param name="from">Affected minimum date.</param>
  /// <param name="to">Affected maximum date.</param>
  /// <param name="search">Affected text search.</param>
  public List<HhEreignis> GetList(ServiceDaten daten, TableReadModel rm, string auid, DateTime? from = null,
      DateTime? to = null, string search = null)
  {
    var db = GetDb(daten);
    search = search.TrimNull() ?? rm?.Search;
    var l = db.HH_Ereignis.Where(a => a.Mandant_Nr == daten.MandantNr);
    if (!string.IsNullOrEmpty(auid))
      l = l.Where(a => a.Soll_Konto_Uid == auid || a.Haben_Konto_Uid == auid);
    var sl = db.HH_Konto.Where(a => a.Mandant_Nr == daten.MandantNr);
    var hl = db.HH_Konto.Where(a => a.Mandant_Nr == daten.MandantNr);
    if (from.HasValue)
    {
      sl = sl.Where(a => a.Gueltig_Von == null || a.Gueltig_Von <= from);
      hl = hl.Where(a => a.Gueltig_Von == null || a.Gueltig_Von <= from);
    }
    if (to.HasValue)
    {
      sl = sl.Where(a => a.Gueltig_Bis == null || a.Gueltig_Bis >= to);
      hl = hl.Where(a => a.Gueltig_Bis == null || a.Gueltig_Bis >= to);
    }
    if (CsbpBase.IsLike(search))
      l = l.Where(a => EF.Functions.Like(a.Bezeichnung, search) || EF.Functions.Like(a.EText, search)
        || EF.Functions.Like(a.Kz, search));
    var l2 = l.Join(sl, a => a.Soll_Konto_Uid, b => b.Uid, (a, b) => new { ev = a, debit = b });
    var l3 = l2.Join(hl, a => a.ev.Haben_Konto_Uid, b => b.Uid, (a, b) => new { a.ev, a.debit, credit = b });
    var l4 = l3.OrderBy(a => a.ev.Mandant_Nr).ThenBy(a => a.ev.Bezeichnung).ThenBy(a => a.ev.Uid).ToList()
      .Select(a =>
      {
        var e = a.ev;
        e.DebitName = a.debit.Name;
        e.DebitFrom = a.debit.Gueltig_Von;
        e.DebitTo = a.debit.Gueltig_Bis;
        e.CreditName = a.credit.Name;
        e.CreditFrom = a.credit.Gueltig_Von;
        e.CreditTo = a.credit.Gueltig_Bis;
        return e;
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
        return lx2;
      }
    }
    return l.ToList();
  }

#pragma warning restore CA1822
}
