#version 330 core
// LearnOpenTK/Chapter2/2-BasicLighting/Shaders/lighting.frag (Phong: ambiente + difusa + especular).
// Unica adaptacao: a cor do objeto (objectColor) vem da textura em vez de uma cor fixa.
out vec4 FragColor;

uniform sampler2D texture0; //Textura do objeto (no original: uniform vec3 objectColor).
uniform vec3 lightColor; //The color of the light.
uniform vec3 lightPos; //The position of the light.
uniform vec3 viewPos; //The position of the view and/or of the player.

in vec3 Normal; //The normal of the fragment is calculated in the vertex shader.
in vec3 FragPos; //The fragment position.
in vec2 TexCoords;

void main()
{
    vec3 objectColor = vec3(texture(texture0, TexCoords));

    //The ambient color is the color where the light does not directly hit the object.
    float ambientStrength = 0.1;
    vec3 ambient = ambientStrength * lightColor;

    //We calculate the light direction, and make sure the normal is normalized.
    vec3 norm = normalize(Normal);
    vec3 lightDir = normalize(lightPos - FragPos); //Note: The light is pointing from the light to the fragment

    //The diffuse part of the phong model.
    float diff = max(dot(norm, lightDir), 0.0); //We make sure the value is non negative with the max function.
    vec3 diffuse = diff * lightColor;

    //The specular light is the light that shines from the object, like light hitting metal.
    float specularStrength = 0.5;
    vec3 viewDir = normalize(viewPos - FragPos);
    vec3 reflectDir = reflect(-lightDir, norm);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 32); //The 32 is the shininess of the material.
    vec3 specular = specularStrength * spec * lightColor;

    //At last we add all the light components together and multiply with the color of the object.
    vec3 result = (ambient + diffuse + specular) * objectColor;
    FragColor = vec4(result, 1.0);
}
