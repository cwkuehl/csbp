// <copyright file="IStockService.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.Services.Apis.Services;

using System;
using System.Collections.Generic;
using BlazorSpa.Base.Models;
using BlazorSpa.Base.Services;
using CSBP.Services.Apis.Models;
using CSBP.Services.Base;

/// <summary>
/// Interface for stock service.
/// </summary>
public interface IStockService
{
  /// <summary>
  /// Returns a CSV file with all data of a form.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="page">Affected page, e.g. "AG100".</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="string1">Affected first string.</param>
  /// <param name="bool1">Affected boolean value.</param>
  /// <param name="dt1">Affected first date time.</param>
  /// <param name="dt2">Affected second date time.</param>
  /// <returns>CSV file as string.</returns>
  ServiceErgebnis<string> GetCsvString(ServiceDaten daten, string page, TableReadModel rm, string string1 = null, bool bool1 = false, DateTime? dt1 = null, DateTime? dt2 = null);

  /// <summary>
  /// Gets a list of stocks.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="inactive">Gets also inactive investments or not.</param>
  /// <param name="desc">Affected Description.</param>
  /// <param name="pattern">Affected Pattern.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="search">Affected text search.</param>
  /// <returns>List of stocks.</returns>
  ServiceErgebnis<List<WpWertpapier>> GetStockList(ServiceDaten daten, TableReadModel rm = null, bool inactive = false,
    string desc = null, string pattern = null, string uid = null, string search = null);

  /// <summary>
  /// Gets a stock.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <returns>Stock or null.</returns>
  ServiceErgebnis<WpWertpapier> GetStock(ServiceDaten daten, string uid);

  /// <summary>
  /// Saves a stock.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="desc">Affected description.</param>
  /// <param name="abbreviation">Affected abbreviation.</param>
  /// <param name="signal1">Affected signal price 1.</param>
  /// <param name="sort">Affected sorting criteria.</param>
  /// <param name="source">Affected source.</param>
  /// <param name="state">Affected state.</param>
  /// <param name="relationuid">Affected relationuid.</param>
  /// <param name="memo">Affected memo.</param>
  /// <param name="type">Affected type.</param>
  /// <param name="currency">Affected currency.</param>
  /// <param name="inv">Create also an investment or not.</param>
  /// <returns>Created or changed stock.</returns>
  ServiceErgebnis<WpWertpapier> SaveStock(ServiceDaten daten, string uid, string desc,
    string abbreviation, decimal? signal1, string sort, string source, string state,
    string relationuid, string memo, string type = null, string currency = null, bool inv = false);

  /// <summary>
  /// Deletes a stock.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="e">Affected entity.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis DeleteStock(ServiceDaten daten, WpWertpapier e);

  /// <summary>
  /// Calculates all stocks.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="desc">Affected description.</param>
  /// <param name="pattern">Affected pattern.</param>
  /// <param name="uid">Affected stock ID.</param>
  /// <param name="date">Affected date.</param>
  /// <param name="inactive">Also inactive investmenst or not.</param>
  /// <param name="search">Affected text search.</param>
  /// <param name="kuid">Affected konfiguration ID.</param>
  /// <param name="state">State of calculation is always updated, cancelling is possible.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis CalculateStocks(ServiceDaten daten, string desc, string pattern, string uid,
    DateTime date, bool inactive, string search, string kuid, StatusTask state);

  /// <summary>
  /// Gets a list of states.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <returns>List of states.</returns>
  ServiceErgebnis<List<MaParameter>> GetStateList(ServiceDaten daten);

  /// <summary>
  /// Gets a list of providers.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <returns>List of providers.</returns>
  ServiceErgebnis<List<MaParameter>> GetProviderList(ServiceDaten daten);

  /// <summary>
  /// Gets a list of configurations.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="state">Affected configuration state.</param>
  /// <returns>List of configurations.</returns>
  ServiceErgebnis<List<WpKonfiguration>> GetConfigurationList(ServiceDaten daten, TableReadModel rm, string state);

  /// <summary>
  /// Gets a configuration.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="def">Returns defaults if empty.</param>
  /// <returns>Configurations or null.</returns>
  ServiceErgebnis<WpKonfiguration> GetConfiguration(ServiceDaten daten, string uid, bool def = false);

  /// <summary>
  /// Saves a configuration.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="desc">Affected description.</param>
  /// <param name="box">Affected box size.</param>
  /// <param name="reversal">Affected reversal.</param>
  /// <param name="method">Affected method.</param>
  /// <param name="duration">Affected duration.</param>
  /// <param name="relative">Is it relative Calculation or not.</param>
  /// <param name="scale">Affected scale.</param>
  /// <param name="state">Affected state.</param>
  /// <param name="memo">Affected memo.</param>
  /// <returns>Created or changed configuration.</returns>
  ServiceErgebnis<WpKonfiguration> SaveConfiguration(ServiceDaten daten, string uid, string desc,
    decimal box, int reversal, int method, int duration, bool relative, int scale,
    string state, string memo);

  /// <summary>
  /// Deletes a configuration.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="e">Affected entity.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis DeleteConfiguration(ServiceDaten daten, WpKonfiguration e);

  /// <summary>
  /// Gets a list of scales.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <returns>List of scales.</returns>
  ServiceErgebnis<List<MaParameter>> GetScaleList(ServiceDaten daten);

  /// <summary>
  /// Gets a list of PnF methods.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <returns>List of PnF methods.</returns>
  ServiceErgebnis<List<MaParameter>> GetMethodList(ServiceDaten daten);

  /// <summary>
  /// Gets a list of prices or rates for a period.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="from">Beginning of the period.</param>
  /// <param name="to">End of the period.</param>
  /// <param name="uid">Affected stock uid.</param>
  /// <param name="relative">Relative prices to relation or not.</param>
  /// <returns>List of prices.</returns>
  ServiceErgebnis<List<SoKurse>> GetPriceList(ServiceDaten daten, DateTime from, DateTime to,
    string uid, bool relative);

  /// <summary>
  /// Gets a list of investments.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="inactive">Gets also inactive investments or not.</param>
  /// <param name="desc">Affected Description.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="stuid">Affected stock ID.</param>
  /// <param name="search">Affected text search.</param>
  /// <returns>List of investments.</returns>
  ServiceErgebnis<List<WpAnlage>> GetInvestmentList(ServiceDaten daten, TableReadModel rm, bool inactive,
    string desc = null, string uid = null, string stuid = null, string search = null);

  /// <summary>
  /// Gets an investment.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <returns>Investment or null.</returns>
  ServiceErgebnis<WpAnlage> GetInvestment(ServiceDaten daten, string uid);

  /// <summary>
  /// Saves an investment.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="stuid">Affected stock ID.</param>
  /// <param name="desc">Affected description.</param>
  /// <param name="memo">Affected memo.</param>
  /// <param name="state">Affected state.</param>
  /// <param name="pfuid">Affected portfolio account ID.</param>
  /// <param name="smuid">Affected settlement account ID.</param>
  /// <param name="icuid">Affected income account ID.</param>
  /// <param name="valuta">Affected value date.</param>
  /// <param name="value">Affected value.</param>
  /// <returns>Created or changed investment.</returns>
  ServiceErgebnis<WpAnlage> SaveInvestment(ServiceDaten daten, string uid, string stuid,
    string desc, string memo, int state, string pfuid, string smuid, string icuid,
    DateTime? valuta, decimal value);

  /// <summary>
  /// Deletes an investment.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="e">Affected entity.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis DeleteInvestment(ServiceDaten daten, WpAnlage e);

  /// <summary>
  /// Calculates all investments.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="desc">Affected Description.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="stuid">Affected stock ID.</param>
  /// <param name="date">Affected date.</param>
  /// <param name="inactive">Also inactive investmenst or not.</param>
  /// <param name="search">Affected text search.</param>
  /// <param name="state">State of calculation is always updated, cancelling is possible.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis CalculateInvestments(ServiceDaten daten, string desc, string uid, string stuid,
    DateTime date, bool inactive, string search, StatusTask state);

  /// <summary>
  /// Gets a list of bookings.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="desc">Affected Description.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="stuid">Affected stock ID.</param>
  /// <param name="inuid">Affected investment ID.</param>
  /// <param name="from">Affected from date.</param>
  /// <param name="to">Affected to date.</param>
  /// <returns>List of bookings.</returns>
  ServiceErgebnis<List<WpBuchung>> GetBookingList(ServiceDaten daten, TableReadModel rm,
    string desc = null, string uid = null, string stuid = null, string inuid = null, DateTime? from = null, DateTime? to = null);

  /// <summary>
  /// Gets a booking.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <returns>Booking or null.</returns>
  ServiceErgebnis<WpBuchung> GetBooking(ServiceDaten daten, string uid);

  /// <summary>
  /// Gets list of events for an investment.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="iuid">Affected investment ID.</param>
  /// <returns>List of events.</returns>
  ServiceErgebnis<List<HhEreignis>> GetEventList(ServiceDaten daten, string iuid);

  /// <summary>
  /// Saves a booking with optional budget booking.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="uid">Affected ID.</param>
  /// <param name="inuid">Affected investment ID.</param>
  /// <param name="date">Affected date.</param>
  /// <param name="payment">Affected payment.</param>
  /// <param name="discount">Affected discount.</param>
  /// <param name="shares">Affected shares.</param>
  /// <param name="interest">Affected interest.</param>
  /// <param name="desc">Affected description.</param>
  /// <param name="memo">Affected memo.</param>
  /// <param name="price">Affected price.</param>
  /// <param name="buid">Affected budget booking ID.</param>
  /// <param name="vd">Affected value date.</param>
  /// <param name="v">Affected value in EUR.</param>
  /// <param name="duid">Affected debit account ID.</param>
  /// <param name="cuid">Affected credit account ID.</param>
  /// <param name="text">Affected posting text.</param>
  /// <returns>Created or changed booking.</returns>
  ServiceErgebnis<WpBuchung> SaveBooking(ServiceDaten daten, string uid, string inuid,
    DateTime date, decimal payment, decimal discount, decimal shares, decimal interest,
    string desc, string memo, decimal price,
    string buid, DateTime vd, decimal v, string duid, string cuid, string text);

  /// <summary>
  /// Deletes a booking.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="e">Affected entity.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis DeleteBooking(ServiceDaten daten, WpBuchung e);

  /// <summary>
  /// Gets a list of prices.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="rm">Affected read model for filtering and sorting.</param>
  /// <param name="uid">Affected stock ID.</param>
  /// <param name="from">Beginning of the period.</param>
  /// <param name="to">End of the period.</param>
  /// <returns>List of prices.</returns>
  ServiceErgebnis<List<WpStand>> GetPriceList(ServiceDaten daten, TableReadModel rm, string uid = null,
    DateTime? from = null, DateTime? to = null);

  /// <summary>
  /// Gets a price.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="stuid">Affected stock ID.</param>
  /// <param name="date">Affected date.</param>
  /// <returns>Price or null.</returns>
  ServiceErgebnis<WpStand> GetPrice(ServiceDaten daten, string stuid, DateTime date);

  /// <summary>
  /// Saves a price.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="stuid">Affected stock ID.</param>
  /// <param name="date">Affected date.</param>
  /// <param name="price">Affected price.</param>
  /// <returns>Created or changed price.</returns>
  ServiceErgebnis<WpStand> SavePrice(ServiceDaten daten, string stuid, DateTime date,
    decimal price);

  /// <summary>
  /// Deletes a price.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="e">Affected entity.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis DeletePrice(ServiceDaten daten, WpStand e);

  /// <summary>
  /// Thinning the prices (1 week stays, 2 months only week closing, 10 months month closing, rest year closing, first and last stay).
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="date">Affected date.</param>
  /// <param name="stuid">Affected stock or null.</param>
  /// <returns>Possibly errors.</returns>
  ServiceErgebnis ThinPrices(ServiceDaten daten, DateTime date, string stuid);

  /// <summary>
  /// Export stocks in csv file.
  /// </summary>
  /// <param name="daten">Service data for database access.</param>
  /// <param name="search">Affected text search.</param>
  /// <param name="desc">Affected description.</param>
  /// <param name="pattern">Affected pattern.</param>
  /// <param name="stuid">Affected stock ID.</param>
  /// <param name="inactive">Also inactive investmenst or not.</param>
  /// <param name="cuid">Affected configuration ID.</param>
  /// <param name="date">Affected date.</param>
  /// <param name="days">Affected konfiguration ID.</param>
  /// <param name="state">State of calculation is always updated, cancelling is possible.</param>
  /// <returns>Csv file as lines array or errors.</returns>
  ServiceErgebnis<List<string>> ExportStocks(ServiceDaten daten, string search, string desc, string pattern, string stuid, bool inactive,
    string cuid, DateTime date, int days, StatusTask state);
}
