using System;
using System.Collections.Generic;
using System.Text;
using Sajam_knjiga.Core.Storage.Serialization;

namespace Sajam_knjiga.Core.Model;

public class IzdavacKnjiga : ISerializable
{
    public int IzdavacId { get; set; }
    public int KnjigaId { get; set; }

    public IzdavacKnjiga()
    {
    }
    public IzdavacKnjiga(int izdavacId, int knjigaId)
    {
        IzdavacId = izdavacId;
        KnjigaId = knjigaId;
    }
    public void FromCSV(string[] values)
    {
        IzdavacId = int.Parse(values[0]);
        KnjigaId = int.Parse(values[1]);
    }
    public string[] ToCSV()
    {
        string[] csvValues =
        {
            IzdavacId.ToString(),
            KnjigaId.ToString()
        };
        return csvValues;
    }
}

