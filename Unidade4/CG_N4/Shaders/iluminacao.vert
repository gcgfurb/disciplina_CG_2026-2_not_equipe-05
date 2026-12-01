#version 330 core
// Copiado sem alteracoes de LearnOpenTK/Chapter2/4-LightingMaps/Shaders/shader.vert (comum a todos os modos: posicao, normal e coordenada de textura)
// (Comentarios sem acento: o tamanho do texto vai ao driver em caracteres; acento ocupa 2 bytes e cortava o fim do shader.)
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aNormal;
layout (location = 2) in vec2 aTexCoords;

uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;

out vec3 Normal;
out vec3 FragPos;
out vec2 TexCoords;

void main()
{
    gl_Position = vec4(aPos, 1.0) * model * view * projection;
    FragPos = vec3(vec4(aPos, 1.0) * model);
    Normal = aNormal * mat3(transpose(inverse(model)));
    TexCoords = aTexCoords;
}