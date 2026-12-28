// <copyright file="FzFahrradRep.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.Services.Repositories;

using BlazorSpa.Base;
using BlazorSpa.Base.Models;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;
using Microsoft.EntityFrameworkCore;

/// <summary>
/// Repository class for table FZ_Fahrrad.
/// </summary>
public partial class FzFahrradRep
{
  /// <summary>
  /// Gets list of bikes.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="search">Affected text search.</param>
  /// <returns>List of bikes.</returns>
  public List<FzFahrrad> GetList(ServiceDaten daten, TableReadModel rm = null, string search = null)
  {
    var db = GetDb(daten);
    search = search.TrimNull() ?? rm?.Search;
    var l = db.FZ_Fahrrad.Where(a => a.Mandant_Nr == daten.MandantNr);
    if (CsbpBase.IsLike(search))
      l = l.Where(a => EF.Functions.Like(a.Bezeichnung, search));
    if (rm != null && !string.IsNullOrEmpty(rm.SortColumn))
    {
      if (rm.NoPaging)
      {
        var l1 = SortList(l, rm.SortColumn);
        return l1.ToList();
      }
      else
      {
        var anz = l.Count();
        rm.PageCount = rm.RowsPerPage == 0 ? 1 : (int)Math.Ceiling(anz / (decimal)(rm.RowsPerPage ?? 0));
        rm.Essence = Resources.M.M1040(anz);
        var l1 = SortList(l, rm.SortColumn);
        var page = Math.Max(1, rm.SelectedPage ?? 1) - 1;
        var rowsPerPage = Math.Max(1, rm.RowsPerPage ?? 1);
        var l2 = l1.Skip(page * rowsPerPage).Take(rowsPerPage).ToList();
        return l2;
      }
    }
    return l.OrderBy(a => a.Bezeichnung).ToList();
  }
}
