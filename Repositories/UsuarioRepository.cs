using System.Collections.Generic;
using System.Linq;
using ExoApi.Contexts;
using ExoApi.Models;

namespace ExoApi.Repositories 
{
    public class UsuarioRepository
    {
        private readonly ExoContext _context;

        public UsuarioRepository(ExoContext context)
        {
            _context = context;
        }

        public IEnumerable<Usuario> Listar()
        {
            return _context.usuarios;
        }

        public void Cadastrar(Usuario usuario)
        {
            _context.usuarios.Add(usuario);
            _context.SaveChanges();
        }

        public void Atualizar(int id, Usuario usuario)
        {
            Usuario usuarioBuscado = _context.usuarios.Find(id);
            if (usuarioBuscado != null) 
            {
                usuarioBuscado.Email = usuario.Email;
                usuarioBuscado.Senha = usuario.Senha;
                _context.usuarios.Update(usuarioBuscado);
                _context.SaveChanges();
            }
        }

        public void Deletar(int id)
        {
            Usuario usuarioBuscado = _context.usuarios.Find(id);
            if (usuarioBuscado != null) 
            {
                _context.usuarios.Remove(usuarioBuscado);
                _context.SaveChanges();
            }
        }

        public Usuario BuscaPorId(int id)
        {
            return _context.usuarios.Find(id);
        }

        public Usuario Login(string email, string senha)
        {
            return _context.usuarios.FirstOrDefault(u => u.Email == email && u.Senha == senha);
        }
    }
}