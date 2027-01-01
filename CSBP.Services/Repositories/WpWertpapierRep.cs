// <copyright file="WpWertpapierRep.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.Services.Repositories;

using System.Collections.Generic;
using System.Linq;
using BlazorSpa.Base;
using BlazorSpa.Base.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Repository class for table WP_Wertpapier.
/// </summary>
public partial class WpWertpapierRep
{
#pragma warning disable CA1822

  /// <summary>
  /// Gets a list of stocks.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="mandantnr">Affected client.</param>
  /// <param name="desc">Affected Description.</param>
  /// <param name="pattern">Affected Pattern.</param>
  /// <param name="uid">Affected stock ID.</param>
  /// <param name="neuid">Not affected ID.</param>
  /// <param name="onlyactive">Only active investments or not.</param>
  /// <param name="search">Affected text search.</param>
  /// <param name="reuid">Affected related stock ID.</param>
  /// <returns>List of stocks.</returns>
  public List<WpWertpapier> GetList(ServiceDaten daten, TableReadModel rm, int mandantnr, string desc,
    string pattern = null, string uid = null, string neuid = null,
    bool onlyactive = false, string search = null, string reuid = null)
  {
    var db = GetDb(daten);
    search = search.TrimNull() ?? rm?.Search;
    var wl = db.WP_Wertpapier.AsNoTracking().Where(a => a.Mandant_Nr == mandantnr);
    if (CsbpBase.IsLike(desc))
      wl = wl.Where(a => EF.Functions.Like(a.Bezeichnung, desc));
    if (!string.IsNullOrEmpty(uid))
      wl = wl.Where(a => a.Uid == uid);
    if (!string.IsNullOrEmpty(neuid))
      wl = wl.Where(a => a.Uid != neuid);
    if (!string.IsNullOrEmpty(reuid))
      wl = wl.Where(a => a.Relation_Uid == reuid);
    var l = wl.GroupJoin(db.WP_Wertpapier.AsNoTracking().Where(a => a.Mandant_Nr == mandantnr),
      a => a.Relation_Uid, b => b.Uid, (a, b) => new { stock = a, relation = b })
      .SelectMany(ab => ab.relation.DefaultIfEmpty(), (a, b) => new { a.stock, relation = b })
      .ToList()
      .Select(a =>
      {
        if (a.relation != null)
        {
          a.stock.RelationDescription = a.relation.Bezeichnung;
          a.stock.RelationSource = a.relation.Datenquelle;
          a.stock.RelationShortcut = a.relation.Kuerzel;
        }
        return a.stock;
      });
    var ls = CsbpBase.IsLike(search);
    var lp = CsbpBase.IsLike(pattern);
    if (ls || lp || onlyactive)
    {
      // l = l.ToList().Where(a => EF.Functions.Like(a.Bezeichnung, text) || EF.Functions.Like(a.Notiz, text)
      //   || EF.Functions.Like(a.StockDescription, text) || EF.Functions.Like(a.StockProvider, text)
      //   || EF.Functions.Like(a.StockShortcut, text) || EF.Functions.Like(a.StockType, text)
      //   || EF.Functions.Like(a.StockCurrency, text));
      var ll = new List<WpWertpapier>();
      foreach (var a in l)
      {
        if ((!ls || Like(a.Bezeichnung, search) || Like(a.Notiz, search)
          || Like(a.Datenquelle, search) || Like(a.Kuerzel, search)
          || Like(a.Type, search) || Like(a.Currency, search) || Like(a.Sorting, search))
          && (!lp || Like(a.Pattern, pattern))
          && (!onlyactive || a.Status != "0"))
          ll.Add(a);
      }
      l = ll;
    }
    if (rm != null && !string.IsNullOrEmpty(rm.SortColumn))
    {
      // Gesucht wurde schon oben.
      // if (CsbpBase.IsLike(rm.Search))
      // {
      //   l = l.Where(a => EF.Functions.Like(a.Benutzer_ID, rm.Search));
      // }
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
        var l1 = SortList(l.AsQueryable(), rm.SortColumn);
        var page = Math.Max(1, rm.SelectedPage ?? 1) - 1;
        var rowsPerPage = Math.Max(1, rm.RowsPerPage ?? 1);
        var l2 = l1.Skip(page * rowsPerPage).Take(rowsPerPage).ToList();
        return l2;
      }
    }
    return l.OrderBy(a => a.Bezeichnung).ToList();
  }

#pragma warning restore CA1822
}
