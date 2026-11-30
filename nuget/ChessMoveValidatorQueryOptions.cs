using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.ChessMoveValidator
{
    /// <summary>
    /// Query options for the Chess Move Validator API
    /// </summary>
    public class ChessMoveValidatorQueryOptions
    {
        /// <summary>
        /// Chess move in SAN (Nf3, exd5, O-O, e8=Q) or long algebraic (Ng1-f3, e2-e4); move numbers and !? annotations are ignored
        /// </summary>
        [JsonProperty("move")]
        public string Move { get; set; }
    }
}
