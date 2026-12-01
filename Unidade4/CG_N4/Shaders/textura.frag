#version 330 core
// Tecla 0 - sem iluminacao: so a cor da textura (LearnOpenTK/Chapter1/5-Textures/Shaders/shader.frag).
out vec4 FragColor;

in vec3 Normal;
in vec3 FragPos;
in vec2 TexCoords;

uniform sampler2D texture0;

void main()
{
    FragColor = texture(texture0, TexCoords);
}
