// <copyright file="EnergyService.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.Services;

using System;
using System.Collections.Generic;
using System.Text;
using AMWD.Protocols.Modbus.Common;
using AMWD.Protocols.Modbus.Tcp;
using BlazorSpa.Base;
using BlazorSpa.Base.Csv;
using BlazorSpa.Base.Models;
using BlazorSpa.Base.Services;
using CSBP.Services.Apis.Models;
using CSBP.Services.Apis.Services;
using CSBP.Services.Base;
using static CSBP.Services.Resources.Messages;

/// <summary>
/// Implementation of energy service.
/// </summary>
public class EnergyService : ServiceBase, IEnergyService
{
  /// <summary>
  /// Returns a CSV file with all data of a form.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="page">Affected page, e.g. "AG100".</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="bool1">1. Boolean parameter.</param>
  /// <returns>CSV file as string.</returns>
  public ServiceErgebnis<string> GetCsvString(ServiceDaten daten, string page, TableReadModel rm, bool bool1 = false)
  {
    var r = new ServiceErgebnis<string>();
    if (!(page == "EN100") || rm == null)
      return r;
    rm.NoPaging = true;
    var cs = new CsvWriter();
    if (page == "EN100")
    {
      var l = EnAbfrageRep.GetList(daten, rm, bool1);
      cs.AddCsvLine(["Mandant_Nr", "Nr", "Sortierung", "Art", "Bezeichnung",
        "Url", "Datentyp", "Schreibbarkeit", "Einheit", "Param1", "Param2", "Param3", "Param4", "Param5",
        "Status", "Notiz", "Angelegt_Am", "Angelegt_Von", "Geaendert_Am", "Geaendert_Von"]);
      foreach (var o in l)
      {
        cs.AddCsvLine([Funktionen.ToString(daten.MandantNr), o.Uid ?? "", o.Sortierung ?? "", o.Art ?? "", o.Bezeichnung ?? "",
          o.Host_Url ?? "", o.Datentyp ?? "", o.Schreibbarkeit ?? "", o.Einheit ?? "", o.Param1 ?? "", o.Param2 ?? "",
          o.Param3 ?? "", o.Param4 ?? "", o.Param5 ?? "", o.Status ?? "", o.Notiz ?? "",
          Funktionen.ToString(o.Angelegt_Am, true), o.Angelegt_Von ?? "", Funktionen.ToString(o.Geaendert_Am, true), o.Geaendert_Von ?? ""]);
      }
    }
    r.Ergebnis = cs.GetContent();
    return r;
  }

  /// <summary>
  /// Gets a list of queries.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="inactive">Gets also inactive investments or not.</param>
  /// <param name="search">Affected text search.</param>
  /// <returns>List of queries.</returns>
  public ServiceErgebnis<List<EnAbfrage>> GetQueryList(ServiceDaten daten, TableReadModel rm = null, bool inactive = false, string search = null)
  {
    var r = new ServiceErgebnis<List<EnAbfrage>>(EnAbfrageRep.GetList(daten, rm, !inactive, search));
    return r;
  }

  /// <summary>
  /// Gets a query.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <returns>Query or null.</returns>
  public ServiceErgebnis<EnAbfrage> GetQuery(ServiceDaten daten, string uid)
  {
    var r = new ServiceErgebnis<EnAbfrage>(EnAbfrageRep.Get(daten, daten.MandantNr, uid));
    return r;
  }

  /// <summary>
  /// Saves a query.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Value of column Uid.</param>
  /// <param name="sortierung">Value of column Sortierung.</param>
  /// <param name="art">Value of column Art.</param>
  /// <param name="bezeichnung">Value of column Bezeichnung.</param>
  /// <param name="hosturl">Value of column Host_Url.</param>
  /// <param name="datentyp">Value of column Datentyp.</param>
  /// <param name="schreibbarkeit">Value of column Schreibbarkeit.</param>
  /// <param name="einheit">Value of column Einheit.</param>
  /// <param name="param1">Value of column Param1.</param>
  /// <param name="param2">Value of column Param2.</param>
  /// <param name="param3">Value of column Param3.</param>
  /// <param name="param4">Value of column Param4.</param>
  /// <param name="param5">Value of column Param5.</param>
  /// <param name="status">Value of column Status.</param>
  /// <param name="notiz">Value of column Notiz.</param>
  /// <returns>Created or changed query.</returns>
  public ServiceErgebnis<EnAbfrage> SaveQuery(ServiceDaten daten, string uid, string sortierung, string art, string bezeichnung, string hosturl, string datentyp, string schreibbarkeit, string einheit, string param1, string param2, string param3, string param4, string param5, string status, string notiz)
  {
    sortierung = sortierung.TrimNull();
    art = art.TrimNull();
    bezeichnung = bezeichnung.TrimNull();
    hosturl = hosturl.TrimNull();
    datentyp = datentyp.TrimNull();
    schreibbarkeit = schreibbarkeit.TrimNull();
    einheit = einheit.TrimNull();
    param1 = param1.TrimNull();
    param2 = param2.TrimNull();
    param3 = param3.TrimNull();
    param4 = param4.TrimNull();
    param5 = param5.TrimNull();
    status = status.TrimNull();
    notiz = notiz.TrimNull();
    var r = new ServiceErgebnis<EnAbfrage>();
    if (string.IsNullOrWhiteSpace(sortierung))
      r.Errors.Add(Message.New(EN003));
    if (string.IsNullOrWhiteSpace(art))
      r.Errors.Add(Message.New(EN004));
    if (string.IsNullOrWhiteSpace(bezeichnung))
      r.Errors.Add(Message.New(EN001));
    if (string.IsNullOrWhiteSpace(hosturl))
      r.Errors.Add(Message.New(EN005));
    if (string.IsNullOrWhiteSpace(datentyp))
      r.Errors.Add(Message.New(EN006));
    if (string.IsNullOrWhiteSpace(param1))
      r.Errors.Add(Message.New(EN007));
    if (string.IsNullOrWhiteSpace(param2))
      r.Errors.Add(Message.New(EN008));
    if (string.IsNullOrWhiteSpace(status))
      r.Errors.Add(Message.New(EN002));
    if (!r.Ok)
      return r;
    var e = (string.IsNullOrEmpty(uid) ? null
      : EnAbfrageRep.Get(daten, daten.MandantNr, uid, true)) ?? new EnAbfrage();
    r.Ergebnis = EnAbfrageRep.Save(daten, daten.MandantNr, uid, sortierung, art, bezeichnung, hosturl, datentyp, schreibbarkeit, einheit, param1, param2, param3, param4, param5, status, notiz, e.Parameter);
    return r;
  }

  /// <summary>
  /// Deletes a query.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="e">Affected entity.</param>
  /// <returns>Possibly errors.</returns>
  public ServiceErgebnis DeleteQuery(ServiceDaten daten, EnAbfrage e)
  {
    var r = new ServiceErgebnis();
    EnAbfrageRep.Delete(daten, e);
    return r;
  }

  /// <summary>
  /// Queries a query.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="q">Affected query.</param>
  /// <returns>Queried value and possibly errors.</returns>
  public ServiceErgebnis<string> QueryQuery(ServiceDaten daten, EnAbfrage q)
  {
    var jsonurl = "";
    var json = "";
    var r = new ServiceErgebnis<string>(QueryQueryIntern(daten, q, ref jsonurl, ref json));
    return r;
  }

  /// <summary>
  /// Queries all queries.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="inactive">Also inactive investmenst or not.</param>
  /// <param name="search">Affected text search.</param>
  /// <param name="state">State of calculation is always updated, cancelling is possible.</param>
  /// <returns>Possibly errors.</returns>
  public ServiceErgebnis QueryQueries(ServiceDaten daten, bool inactive, string search, StatusTask state)
  {
    var r = new ServiceErgebnis();
    var l = EnAbfrageRep.GetList(daten, null, !inactive, search);
    var m1 = true;
    var json = "";
    var jsonurl = "";
    foreach (var q in l)
    {
      if (state.IstAbbruch())
        break;
      var wert = QueryQueryIntern(daten, q, ref jsonurl, ref json);
      if (!string.IsNullOrWhiteSpace(wert))
      {
        var einheit = string.IsNullOrWhiteSpace(q.Einheit) ? "" : $" {q.Einheit}";
        state.SetMeldung($"{Functions.Iif(m1, "", "  ")}{q.Bezeichnung}: {wert}{einheit}", true, "  ");
        m1 = false;
      }
    }
    return r;
  }

  /// <summary>
  /// Writes a value to a query.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="q">Affected query.</param>
  /// <param name="value">Value to write.</param>
  /// <returns>Possibly errors.</returns>
  public ServiceErgebnis WriteQuery(ServiceDaten daten, EnAbfrage q, string value)
  {
    var r = new ServiceErgebnis();
    if (q == null || q.Art != "MODBUS-TCP" || string.IsNullOrWhiteSpace(q.Uid) || string.IsNullOrWhiteSpace(q.Art)
      || string.IsNullOrWhiteSpace(q.Host_Url) || string.IsNullOrWhiteSpace(q.Datentyp) || string.IsNullOrWhiteSpace(q.Param1)
      || string.IsNullOrWhiteSpace(q.Param2) || string.IsNullOrWhiteSpace(value))
    {
      r.Errors.Add(Message.New(EN009));
      return r;
    }
    var arr = q.Host_Url.Split(':');
    var host = arr[0];
    var port = arr.Length > 1 ? Functions.ToInt32(arr[1]) : 502;
    using var client = new ModbusTcpClient(host, port);
    byte unitId = q.Param1 != null ? (byte)Functions.ToInt32(q.Param1) : (byte)1;
    ushort address = q.Param2 != null ? (ushort)Functions.ToInt32(q.Param2) : (ushort)1;
    ushort count = q.Param3 != null ? (ushort)Functions.ToInt32(q.Param3) : (ushort)1;
    decimal factor = Functions.ToDecimal(q.Param4) ?? 0m;
    var dt = q.Datentyp.Split('|')[0];
    factor = factor != 0 ? 1 / factor : 1m;
    var d = 0m;
    ushort us = 0;
    if (dt == "uint16")
    {
      d = (Functions.ToDecimal(value) ?? 0m) * factor;
      us = (ushort)Funktionen.ToInt32(Funktionen.ToString(d));
    }
    else if (dt == "int16")
    {
      d = (Functions.ToDecimal(value) ?? 0m) * factor;
      us = (ushort)Funktionen.ToInt32(Funktionen.ToString(d));
    }
    //// else if (dt == "int32") // TODO int32, int64, uint32, uint64
    //// {
    ////   d = Functions.ToInt32(value) * factor;
    //// }
    //// else if (dt == "decimal")
    //// {
    ////   d = (Functions.ToDecimal(value, -1, true) ?? 0m) * factor;
    //// }
    else
    {
      r.Errors.Add(Message.New(EN009));
      return r;
    }
    //// else if (dt == "string")
    //// {
    ////   return wert;
    //// }
    //// else
    ////   return $"JSON-Datentyp {q.Datentyp} nicht unterstützt.";
    var regs = new List<HoldingRegister>();
    regs.Add(new HoldingRegister { Address = address, Value = us });
    client.WriteMultipleHoldingRegistersAsync(unitId, regs).GetAwaiter().GetResult();
    return r;
  }

  /// <summary>
  /// Gets a list of states.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <returns>List of states.</returns>
  public ServiceErgebnis<List<MaParameter>> GetStateList(ServiceDaten daten)
  {
    var l = new List<MaParameter>
    {
      new() { Schluessel = "1", Wert = Enum_state_active },
      new() { Schluessel = "0", Wert = Enum_state_inactive },
      new() { Schluessel = "2", Wert = Enum_state_nocalc },
    };
    var r = new ServiceErgebnis<List<MaParameter>>(l);
    return r;
  }

  /// <summary>
  /// Gets a list of kinds.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <returns>List of kinds.</returns>
  public ServiceErgebnis<List<MaParameter>> GetKindList(ServiceDaten daten)
  {
    var l = new List<MaParameter>
    {
      new() { Schluessel = "MODBUS-TCP", Wert = "Modbus-TCP" },
      new() { Schluessel = "JSON", Wert = "HTTP(S)-JSON" },
    };
    var r = new ServiceErgebnis<List<MaParameter>>(l);
    return r;
  }

  /// <summary>
  /// Gets a list of datatypes.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <returns>List of datatypes.</returns>
  public ServiceErgebnis<List<MaParameter>> GetDatatypeList(ServiceDaten daten)
  {
    var l = new List<MaParameter>
    {
      new() { Schluessel = "int16", Wert = "int16, Integer 16" },
      new() { Schluessel = "int32", Wert = "int32, Integer 32" },
      new() { Schluessel = "uint16", Wert = "uint16, Unsigned Integer 16" },
      new() { Schluessel = "decimal", Wert = "decimal, Dezimalzahl" },
      new() { Schluessel = "string", Wert = "string, Zeichenkette" },
    };
    var r = new ServiceErgebnis<List<MaParameter>>(l);
    return r;
  }

  /// <summary>
  /// Gets a value from JSON according to the query definition.
  /// </summary>
  /// <param name="q">Affected query.</param>
  /// <param name="json">JSON string.</param>
  /// <returns>Value from JSON.</returns>
  private static string GetDatentypJsonValue(EnAbfrage q, string json)
  {
    var wert = Funktionen.Between(json, q.Param1, q.Param2);
    var arr = q.Datentyp.Split('|');
    var dt = arr[0];
    var az = arr.Length > 1 ? arr[1] : null; // Enum, Aufzählung
    var faktor = Functions.ToDecimal(q.Param4) ?? 0m;
    var d = 0m;
    if (dt == "uint16")
    {
      d = Functions.ToInt32(wert);
    }
    else if (dt == "int16")
    {
      d = Functions.ToInt32(wert);
    }
    else if (dt == "int32")
    {
      d = Functions.ToInt32(wert);
    }
    else if (dt == "decimal")
    {
      d = Functions.ToDecimal(wert, -1, true) ?? 0m;
    }
    else if (dt == "string")
    {
      return wert;
    }
    else
      return $"JSON-Datentyp {q.Datentyp} nicht unterstützt.";

    if (faktor != 0)
      d *= faktor;
    string sw;
    if (!string.IsNullOrWhiteSpace(q.Param5))
      sw = d.ToString(q.Param5);
    else
      sw = Funktionen.ToString(d, 0);
    if (az != null)
    {
      var wen = Funktionen.Between(az, $"{sw}=", ";");
      if (wen == null)
        wen = Funktionen.Between(az, "_=", ";");
      if (wen != null)
        sw = wen;
    }
    return sw;
  }

  /// <summary>
  /// Gets a value from Modbus registers according to the query definition.
  /// </summary>
  /// <param name="q">Affected query.</param>
  /// <param name="registers">List of Modbus registers.</param>
  /// <returns>Value from Modbus registers.</returns>
  private static string GetDatentypModbusValue(EnAbfrage q, IReadOnlyList<HoldingRegister> registers)
  {
    var arr = q.Datentyp.Split('|');
    var dt = arr[0];
    var az = arr.Length > 1 ? arr[1] : null; // Enum, Aufzählung
    var faktor = Functions.ToDecimal(q.Param4) ?? 0m;
    var d = 0m;
    if (dt == "uint16")
    {
      d = registers[0].GetUInt16();
    }
    else if (dt == "int16")
    {
      d = registers[0].GetInt16();
    }
    else if (dt == "int32")
    {
      d = registers.GetInt32();
    }
    else if (dt == "decimal")
    {
      d = (decimal)registers.GetDouble();
    }
    else if (dt == "string")
    {
      // var l = registers.Count;
      // var s = registers.GetString(l, reverseByteOrderPerRegister: true);
      var sb = new StringBuilder();
      foreach (var r in registers)
        sb.Append((char)r.Value);
      var s2 = sb.ToString().TrimEnd('\0');
      return s2;
    }
    else
      return $"Datentyp {q.Datentyp} nicht unterstützt.";

    if (faktor != 0)
      d *= faktor;
    string sw;
    if (!string.IsNullOrWhiteSpace(q.Param5))
      sw = d.ToString(q.Param5);
    else
      sw = Funktionen.ToString(d, 0);
    if (az != null)
    {
      var wen = Funktionen.Between(az, $"{sw}=", ";");
      if (wen == null)
        wen = Funktionen.Between(az, "_=", ";");
      if (wen != null)
        sw = wen;
    }
    return sw;
  }

  /// <summary>
  /// Queries a query.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="q">Affected query.</param>
  /// <returns>Queried value and possibly errors.</returns>
  private static string QueryQueryIntern(ServiceDaten daten, EnAbfrage q, ref string jsonurl, ref string json)
  {
    var wert = (string)null;
    if (q.Art == "MODBUS-TCP")
    {
      var arr = q.Host_Url.Split(':');
      var host = arr[0];
      var port = arr.Length > 1 ? Functions.ToInt32(arr[1]) : 502;
      using var client = new ModbusTcpClient(host, port);
      byte unitId = q.Param1 != null ? (byte)Functions.ToInt32(q.Param1) : (byte)1;
      ushort address = q.Param2 != null ? (ushort)Functions.ToInt32(q.Param2) : (ushort)1;
      ushort count = q.Param3 != null ? (ushort)Functions.ToInt32(q.Param3) : (ushort)1;
      var registers = client.ReadHoldingRegistersAsync(unitId, address, count).GetAwaiter().GetResult(); // .Select(r => r.Value).ToArray();
      wert = GetDatentypModbusValue(q, registers);
    }
    else if (q.Art == "JSON")
    {
      if (q.Host_Url != jsonurl)
      {
        try
        {
          var client = new HttpClient
          {
            Timeout = TimeSpan.FromSeconds(5),
          };
          json = client.GetStringAsync(q.Host_Url).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
          throw new Exception($"Fehler bei Abfrage {q.Bezeichnung} von {q.Host_Url}: {ex.Message}");
        }
      }
      if (!string.IsNullOrWhiteSpace(json))
      {
        jsonurl = q.Host_Url;
        wert = GetDatentypJsonValue(q, json);
      }
    }
    return wert;
  }
}
