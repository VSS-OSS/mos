using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace MOS.MANAGER.Base
{
    /// <summary>
    /// Sinh dieu kien dang IN cho danh sach lon: Oracle chi cho toi da 1000 phan tu trong mot menh de IN (ORA-01795),
    /// nen danh sach duoc cat thanh tung nhom 1000 phan tu roi noi voi nhau bang OR.
    /// </summary>
    public static class InClausePredicate
    {
        private const int MAX_IN_CLAUSE_SIZE = 1000;

        /// <summary>
        /// Vi du: InClausePredicate.Build&lt;V_HIS_TREATMENT_11, long&gt;(ids, chunk =&gt; o =&gt; chunk.Contains(o.ID))
        /// </summary>
        /// <param name="values">Danh sach gia tri can so khop (khong duoc rong)</param>
        /// <param name="chunkPredicate">Ham sinh dieu kien cho mot nhom gia tri</param>
        public static Expression<Func<T, bool>> Build<T, TValue>(List<TValue> values, Func<List<TValue>, Expression<Func<T, bool>>> chunkPredicate)
        {
            Expression<Func<T, bool>> predicate = PredicateBuilder.False<T>();
            for (int i = 0; i < values.Count; i += MAX_IN_CLAUSE_SIZE)
            {
                List<TValue> chunk = values.GetRange(i, Math.Min(MAX_IN_CLAUSE_SIZE, values.Count - i));
                predicate = predicate.Or(chunkPredicate(chunk));
            }
            return predicate;
        }
    }
}
