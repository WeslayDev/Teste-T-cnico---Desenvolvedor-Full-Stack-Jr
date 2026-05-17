# ReservaDeSalaAPI

Projeto para reserva de salas (backend .NET + frontend HTML/CSS/JS simples)

Como rodar o projeto:

1. Instale o .NET 6/7/8 SDK ou versões mais recente
2. Abra o terminal na pasta do projeto
3. Dê o comando para restaurar pacotes:
   
   dotnet restore
   
4. Se caso for necessario, rode as migrations:
   
   dotnet ef database update
   
5. Agora inicie a API:
   
   dotnet run
   
6. Acesse o Swagger em [http://localhost:5209/swagger](http://localhost:5209/swagger)

Nota: O Swagger funciona, mas o preenchimento do body não está totalmente funcional.

### Frontend
1. Abra a pasta frontend/
2. Recomendo rodar em um servidor local: 
   
   npx serve .
   
   Ou  
   
   python3 -m http.server
   
3. Para acessar: [http://localhost:3000](http://localhost:3000) ou a porta mostrada no terminal.
4. Nota: Essa parte não ficou totalmente funcional, mas é possível testar as requisições usando o Swagger.

### Scripts ou migrations do banco
Os scripts de criação e atualização do banco podem ser encontrados em `/Migrations/` do backend.
- Para rodar:
    
    dotnet ef database update
    
- O banco SQLite gerado está no arquivo `ReservaDeSalaAPI.db`.

## Commits
Os commits seguem a convenção semântica, cada etapa, cada alteração teve um commit específico, com mensagens claras e descritivas, facilitando o entendimento do histórico do projeto.

## Autor
WeslayDev

Notal final: Fiz até onde eu consegui. Houve imprevistos, dificuldades. Não consegui concluir tudo e fazer perfeito, mas fui até onde eu pude. Mesmo utilizando IA para me ajudar quando travei,
ainda assim fiquei limitado sem alguem para me ajudar. 
