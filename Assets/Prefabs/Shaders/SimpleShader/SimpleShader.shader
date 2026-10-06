Shader "Unlit/Shader" // Название шейдера
{
    Properties // Блок свойств
    {
        _MainTex ("Inspector Texture", 2D) = "white" {}//Главная текстура
        _Color ("Inspector Color", Color) = (1, 1, 1, 1) //Добавляем цвет в инспектор
    }

    SubShader
    {
        Pass // Определяем проход
        {
            CGPROGRAM // Переходим на язык HLSL

			// Указываем, как называется функция вертексного шейдера
            #pragma vertex vert
            // Указываем, как называется функция фрагментного шейдера
            #pragma fragment frag

			// Подключаем полезные функции
            #include "UnityCG.cginc"

			// Создаём параметр цвета. Если параметр имеет такое же имя и тип, как и параметр в блоке Properties, то их значения будут одинаковыми.
            fixed4 _Color;

            //Создаем параметр текстуры.
            sampler2D _MainTex;
	
			// Функция обработки вершин
            appdata_full vert (appdata_full v)
            {
                appdata_full o;
                o.vertex = UnityObjectToClipPos(v.vertex); // Преобразовываем координаты объекта в координаты на экране 
                return o;
            }
			
			// Функция обработки полигонов
            fixed4 frag (appdata_full i): SV_Target
            {
                return tex2D(_MainTex, i.texcoord.xy);
            }

            ENDCG
        }
    }
}