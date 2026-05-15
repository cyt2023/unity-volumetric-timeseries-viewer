Shader "Custom/AlwaysOnTopLine"
{
    SubShader
    {
        Tags { "Queue"="Overlay" "RenderType"="Transparent" }
        Pass
        {
            ZTest Always       // 永远通过深度测试
            ZWrite Off         // 不写入深度缓冲
            Blend SrcAlpha OneMinusSrcAlpha  // 透明混合
            Cull Off           // 双面渲染
        }
    }
}
