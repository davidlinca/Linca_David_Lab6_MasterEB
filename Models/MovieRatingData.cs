using Microsoft.ML.Data;
using Linca_David_Lab6_MasterEB.Models;

namespace Linca_David_Lab6_MasterEB.Models
{
    public class MovieRatingData
    {
        [LoadColumn(0)]
        public float userId;
        [LoadColumn(1)]
        public float movieId;
        [LoadColumn(2)]
        public float Label;
    }
}
