# Validação realizada

- Ambiente: Linux x64, SDK .NET 10.0.401, OpenTK 4.9.4 e renderização OpenGL por software.
- Compilação dos cinco projetos e da solução: zero erros e zero avisos.
- Verificação dos 72 pontos, raio, deslocamento e pontos cardinais do círculo.
- Verificação do estado inicial, translação, rotação e raio positivo do Sr. Palito.
- Verificação dos extremos da Bézier, influência dos controles, amostragem e seleção cíclica.
- Verificação da BBox inscrita e aceitação/rejeição de pontos no limite circular.
- Abertura e fechamento das cinco janelas OpenTK.
- Teste da barra de espaço em todas as sete primitivas, incluindo retorno a Points.
- Teste de movimento, aumento do raio e rotação do Sr. Palito.
- Teste de movimento e seleção dos controles da spline e teclas + e vírgula.
- Teste de movimento do joystick até o limite do círculo maior.
- Comparação visual com os executáveis de referência disponibilizados no repositório.

As capturas em `Capturas` foram obtidas executando estes projetos. Não foi realizado teste nativo no Windows; o projeto inclui as configurações e instruções de execução nessa plataforma.
