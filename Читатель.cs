using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ConsoleApp1
{
    public class Читатель
    {
        private string ФИО;
        private string Читательский_Билет;

        public Выдача Выдача
        {
            get => default;
            set
            {
            }
        }

        public void Взять_Книгу()
        {
            throw new System.NotImplementedException();
        }

        public void Вернуть_Книгу()
        {
            throw new System.NotImplementedException();
        }
    }
}