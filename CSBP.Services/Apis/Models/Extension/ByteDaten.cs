// <copyright file="ByteDaten.cs" company="cwkuehl.de">
// Copyright (c) cwkuehl.de. All rights reserved.
// </copyright>

namespace CSBP.Services.Apis.Models;

using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Xml.Linq;
using BlazorSpa.Base;
using CSBP.Services.Base;
using CSBP.Services.Resources;

/// <summary>
/// Entity class for table Byte_Daten.
/// </summary>
public partial class ByteDaten : ModelBase
{
  /// <summary>Gets or sets the file name.</summary>
  [NotMapped]
  public string Filename { get; set; }

  /// <summary>Gets or sets the description.</summary>
  [NotMapped]
  public string Description { get; set; }

  /// <summary>Gets or sets the date.</summary>
  [NotMapped]
  public DateTime? Date { get; set; }

  /// <summary>Gets or sets the size.</summary>
  [NotMapped]
  public int Size { get; set; }

  /// <summary>Gets the base64 url.</summary>
  [NotMapped]
  public string Base64Url
  {
    get
    {
      if (Bytes == null || Bytes.Length <= 0)
        return null;
      var ext = System.IO.Path.GetExtension(Filename ?? "").ToLower();
      var mime = Funktionen.GetImageMimeType(ext);
      return $"data:{mime};base64,{Convert.ToBase64String(Bytes)}";
    }
  }

  /// <summary>
  /// Parses metadata.
  /// </summary>
  public void ParseMetadata()
  {
    var doc = XDocument.Parse(Funktionen.TrimNull(Metadaten) ?? "<image></image>");
    var image = doc.Element("image");
    Filename = image?.Element("file")?.Value;
    Description = image?.Element("text")?.Value.Trim();
    if (DateTimeOffset.TryParse(image?.Element("date")?.Value, out var date))
      Date = date.DateTime;
    else
      Date = null;
    Size = Funktionen.ToInt32(image?.Element("size")?.Value);
  }
}
