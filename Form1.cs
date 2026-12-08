using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Element_Ders4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Sayı girişlerini güvenli şekilde kontrol et (boşlukları temizleyerek)
            if (!double.TryParse(maskedTextBox1.Text.Trim(), out double number1) ||
                !double.TryParse(maskedTextBox2.Text.Trim(), out double number2))
            {
                MessageBox.Show("Lütfen her iki kutuya da geçerli bir sayı giriniz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. İşlem seçilip seçilmediğini kontrol et
            if (string.IsNullOrWhiteSpace(comboBox1.Text))
            {
                MessageBox.Show("Lütfen bir işlem seçiniz (+, -, *, /).", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            char pickedOperator = comboBox1.Text.Trim()[0];
            double result = 0;

            // 3. Dört işlem hesaplaması
            switch (pickedOperator)
            {
                case '+':
                    result = number1 + number2;
                    break;
                case '-':
                    result = number1 - number2;
                    break;
                case '*':
                    result = number1 * number2;
                    break;
                case '/':
                    if (number2 == 0)
                    {
                        MessageBox.Show("Bir sayı sıfıra bölünemez!", "Matematik Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    result = number1 / number2;
                    break;
                default:
                    MessageBox.Show("Lütfen geçerli bir işlem seçiniz (+, -, *, /).", "Geçersiz İşlem", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return; // Geçersiz işlemde listBox'a 0 yazdırmadan metottan çıkar
            }

            // 4. İşlemi ve sonucunu açık şekilde listeye ekle
            listBox1.Items.Add($"{number1} {pickedOperator} {number2} = {result}");
        }

    }
}
