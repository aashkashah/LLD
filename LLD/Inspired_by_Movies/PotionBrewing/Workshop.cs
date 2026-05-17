using System;
using System.Collections.Generic;
using System.Text;

namespace LLD.Inspired_by_Movies.PotionBrewing
{
    public class Workshop
    {
        public StoreRoom _Store = new();
        public List<Student> _Students = [];

        public Workshop(StoreRoom store, List<Student> students)
        {
            this._Store = store;
            this._Students = students;
        }

        public void Brew(int stidentId, int recipeId)
        {
            // brew state - preparing
            // check for available ingredients

            // put lock on store
            // brew state brewing

            // update ingredients

            // create history of potion brewed

            // release lock

            // return brew status
            // brew state completed or failed

        }
    }
}
