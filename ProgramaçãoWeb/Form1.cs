using ProgramaçãoWeb.Models;
using ProgramaçãoWeb.Services;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace ProgramaçãoWeb
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Importante: Adicionamos 'async' para o botão poder esperar a resposta da API
        private async void btnEntrar_Click(object sender, EventArgs e)
        {
            btnEntrar.Enabled = false;

            Usuario user = new Usuario { Login = txtUsuario.Text, Senha = txtSenha.Text };
            AutenticacaoService auth = new AutenticacaoService();

            // Chamamos a validação
            var resultado = await auth.ValidarLoginComDetalhes(user);

            if (resultado.Sucesso)
            {
                MessageBox.Show("Login realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Se der erro, ele vai mostrar o que o servidor do Aluno 2 respondeu
                MessageBox.Show($"Erro: {resultado.Mensagem}", "Falha Técnica", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            btnEntrar.Enabled = true;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnEntrar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            // Substitua pelo link do seu perfil
            string url = "https://github.com/NicksYZ0-dev";

            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }    
    }
}