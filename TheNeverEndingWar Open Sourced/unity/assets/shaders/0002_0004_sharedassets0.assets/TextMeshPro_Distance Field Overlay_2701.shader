//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "TextMeshPro/Distance Field Overlay" {
Properties {

_FaceTex ("Face Texture", 2D) = "white" { }

_FaceUVSpeedX ("Face UV Speed X", Range(-5, 5)) = 0.0

_FaceUVSpeedY ("Face UV Speed Y", Range(-5, 5)) = 0.0

_FaceColor ("Face Color", Color) = (1,1,1,1)

_FaceDilate ("Face Dilate", Range(-1, 1)) = 0.0

_OutlineColor ("Outline Color", Color) = (0,0,0,1)

_OutlineTex ("Outline Texture", 2D) = "white" { }

_OutlineUVSpeedX ("Outline UV Speed X", Range(-5, 5)) = 0.0

_OutlineUVSpeedY ("Outline UV Speed Y", Range(-5, 5)) = 0.0

_OutlineWidth ("Outline Thickness", Range(0, 1)) = 0.0

_OutlineSoftness ("Outline Softness", Range(0, 1)) = 0.0

_Bevel ("Bevel", Range(0, 1)) = 0.5

_BevelOffset ("Bevel Offset", Range(-0.5, 0.5)) = 0.0

_BevelWidth ("Bevel Width", Range(-0.5, 0.5)) = 0.0

_BevelClamp ("Bevel Clamp", Range(0, 1)) = 0.0

_BevelRoundness ("Bevel Roundness", Range(0, 1)) = 0.0

_LightAngle ("Light Angle", Range(0, 6.28319)) = 3.1415998935699463

_SpecularColor ("Specular", Color) = (1,1,1,1)

_SpecularPower ("Specular", Range(0, 4)) = 2.0

_Reflectivity ("Reflectivity", Range(5, 15)) = 10.0

_Diffuse ("Diffuse", Range(0, 1)) = 0.5

_Ambient ("Ambient", Range(1, 0)) = 0.5

_BumpMap ("Normal map", 2D) = "bump" { }

_BumpOutline ("Bump Outline", Range(0, 1)) = 0.0

_BumpFace ("Bump Face", Range(0, 1)) = 0.0

_ReflectFaceColor ("Reflection Color", Color) = (0,0,0,1)

_ReflectOutlineColor ("Reflection Color", Color) = (0,0,0,1)

_Cube ("Reflection Cubemap", Cube) = "black" { }

_EnvMatrixRotation ("Texture Rotation", Vector) = (0,0,0,0)

_UnderlayColor ("Border Color", Color) = (0,0,0,0.5)

_UnderlayOffsetX ("Border OffsetX", Range(-1, 1)) = 0.0

_UnderlayOffsetY ("Border OffsetY", Range(-1, 1)) = 0.0

_UnderlayDilate ("Border Dilate", Range(-1, 1)) = 0.0

_UnderlaySoftness ("Border Softness", Range(0, 1)) = 0.0

_GlowColor ("Color", Color) = (0,1,0,0.5)

_GlowOffset ("Offset", Range(-1, 1)) = 0.0

_GlowInner ("Inner", Range(0, 1)) = 0.05000000074505806

_GlowOuter ("Outer", Range(0, 1)) = 0.05000000074505806

_GlowPower ("Falloff", Range(1, 0)) = 0.75

_WeightNormal ("Weight Normal", Float) = 0.0

_WeightBold ("Weight Bold", Float) = 0.5

_ShaderFlags ("Flags", Float) = 0.0

_ScaleRatioA ("Scale RatioA", Float) = 1.0

_ScaleRatioB ("Scale RatioB", Float) = 1.0

_ScaleRatioC ("Scale RatioC", Float) = 1.0

_MainTex ("Font Atlas", 2D) = "white" { }

_TextureWidth ("Texture Width", Float) = 512.0

_TextureHeight ("Texture Height", Float) = 512.0

_GradientScale ("Gradient Scale", Float) = 5.0

_ScaleX ("Scale X", Float) = 1.0

_ScaleY ("Scale Y", Float) = 1.0

_PerspectiveFilter ("Perspective Correction", Range(0, 1)) = 0.875

_Sharpness ("Sharpness", Range(-1, 1)) = 0.0

_VertexOffsetX ("Vertex OffsetX", Float) = 0.0

_VertexOffsetY ("Vertex OffsetY", Float) = 0.0

_MaskCoord ("Mask Coordinates", Vector) = (0,0,32767,32767)

_ClipRect ("Clip Rect", Vector) = (-32767,-32767,32767,32767)

_MaskSoftnessX ("Mask SoftnessX", Float) = 0.0

_MaskSoftnessY ("Mask SoftnessY", Float) = 0.0

_StencilComp ("Stencil Comparison", Float) = 8.0

_Stencil ("Stencil ID", Float) = 0.0

_StencilOp ("Stencil Operation", Float) = 0.0

_StencilWriteMask ("Stencil Write Mask", Float) = 255.0

_StencilReadMask ("Stencil Read Mask", Float) = 255.0

_CullMode ("Cull Mode", Float) = 0.0

_ColorMask ("Color Mask", Float) = 15.0

}
SubShader {
 Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay" "RenderType" = "Transparent" }
 Pass {
  Tags { "IGNOREPROJECTOR" = "true" "QUEUE" = "Overlay" "RenderType" = "Transparent" }
 ZTest Always
 ZWrite Off
 Cull Off
  GpuProgramID 20672
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
vec3 u_xlat9;
vec2 u_xlat14;
float u_xlat16;
float u_xlat22;
bool u_xlatb22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat14.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat14.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat14.xy;
    u_xlat14.xy = abs(u_xlat14.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat14.xy = u_xlat2.ww / u_xlat14.xy;
    u_xlat22 = dot(u_xlat14.xy, u_xlat14.xy);
    u_xlat22 = inversesqrt(u_xlat22);
    u_xlat2.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat9.x = _Sharpness + 1.0;
    u_xlat2.x = u_xlat9.x * u_xlat2.x;
    u_xlat9.x = u_xlat22 * u_xlat2.x;
    u_xlat16 = (-_PerspectiveFilter) + 1.0;
    u_xlat16 = u_xlat16 * abs(u_xlat9.x);
    u_xlat22 = u_xlat22 * u_xlat2.x + (-u_xlat16);
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat3.xyz = u_xlat2.xxx * u_xlat3.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat6.xyz = u_xlat1.xyz * u_xlat2.xxx;
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat6.xyz);
    u_xlat22 = abs(u_xlat2.x) * u_xlat22 + u_xlat16;
    u_xlatb2.x = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat9.x = (u_xlatb2.x) ? u_xlat22 : u_xlat9.x;
    u_xlatb22 = 0.0>=in_TEXCOORD0.w;
    u_xlat22 = u_xlatb22 ? 1.0 : float(0.0);
    u_xlat2.x = (-_WeightNormal) + _WeightBold;
    u_xlat22 = u_xlat22 * u_xlat2.x + _WeightNormal;
    u_xlat22 = u_xlat22 * 0.25 + _FaceDilate;
    u_xlat22 = u_xlat22 * _ScaleRatioA;
    u_xlat9.z = u_xlat22 * 0.5;
    vs_TEXCOORD1.yw = u_xlat9.xz;
    u_xlat2.x = 0.5 / u_xlat9.x;
    u_xlat9.x = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat9.x = (-_OutlineSoftness) * _ScaleRatioA + u_xlat9.x;
    u_xlat9.x = u_xlat9.x * 0.5 + (-u_xlat2.x);
    vs_TEXCOORD1.x = (-u_xlat22) * 0.5 + u_xlat9.x;
    u_xlat22 = (-u_xlat22) * 0.5 + 0.5;
    vs_TEXCOORD1.z = u_xlat2.x + u_xlat22;
    u_xlat2 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat2 = min(u_xlat2, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat2.xy);
    vs_TEXCOORD2.xy = (-u_xlat2.zw) + u_xlat0.xy;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat14.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = u_xlat1.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat1.xxx + u_xlat0.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat1.zzz + u_xlat0.xyz;
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
float u_xlat4;
mediump vec4 u_xlat16_4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
float u_xlat9;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4 = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * vec3(u_xlat4);
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_0.xyz = u_xlat0.xyz * vec3(u_xlat4) + u_xlat16_2.xyz;
    u_xlat16_0.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat4 = _OutlineSoftness * _ScaleRatioA;
    u_xlat9 = u_xlat4 * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat4 * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat9 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
bvec3 u_xlatb6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat9;
float u_xlat21;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat30;
uint u_xlatu30;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat2.wwww + u_xlat3;
    u_xlat3.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat3.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat3.xy;
    u_xlat3.xy = abs(u_xlat3.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat3.xy = u_xlat2.ww / u_xlat3.xy;
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = inversesqrt(u_xlat28);
    u_xlat21 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat30 = _Sharpness + 1.0;
    u_xlat21 = u_xlat30 * u_xlat21;
    u_xlat4.y = u_xlat28 * u_xlat21;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat4.y);
        u_xlat5.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat5.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat5.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat30 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat5.xyz = vec3(u_xlat30) * u_xlat5.xyz;
        u_xlat6.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat6.xyz;
        u_xlatu30 = gl_ViewID_OVR;
        u_xlat6.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu30)].xyz;
        u_xlat30 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat6.xyz = vec3(u_xlat30) * u_xlat6.xyz;
        u_xlat30 = dot(u_xlat5.xyz, u_xlat6.xyz);
        u_xlat28 = u_xlat28 * u_xlat21 + (-u_xlat27);
        u_xlat4.y = abs(u_xlat30) * u_xlat28 + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat4.w = u_xlat0.x * 0.5;
    u_xlat27 = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat28 = 0.5 / u_xlat4.y;
    u_xlat4.z = u_xlat27 + u_xlat28;
    u_xlat27 = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat27 = (-_OutlineSoftness) * _ScaleRatioA + u_xlat27;
    u_xlat27 = u_xlat27 * 0.5 + (-u_xlat28);
    u_xlat4.x = (-u_xlat0.x) * 0.5 + u_xlat27;
    u_xlat5 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat5 = min(u_xlat5, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    u_xlat16_7.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_8.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb6.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_7;
        hlslcc_movcTemp.x = (u_xlatb6.x) ? u_xlat16_7.x : u_xlat16_8.x;
        hlslcc_movcTemp.y = (u_xlatb6.y) ? u_xlat16_7.y : u_xlat16_8.y;
        hlslcc_movcTemp.z = (u_xlatb6.z) ? u_xlat16_7.z : u_xlat16_8.z;
        u_xlat16_7 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_7.xyz : in_COLOR0.xyz;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat5.xy);
    vs_TEXCOORD2.xy = (-u_xlat5.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat3.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat0.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    gl_Position = u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
float u_xlat4;
mediump vec4 u_xlat16_4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
float u_xlat9;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4 = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * vec3(u_xlat4);
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_0.xyz = u_xlat0.xyz * vec3(u_xlat4) + u_xlat16_2.xyz;
    u_xlat16_0.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat4 = _OutlineSoftness * _ScaleRatioA;
    u_xlat9 = u_xlat4 * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat4 * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat9 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
vec3 u_xlat9;
vec2 u_xlat14;
float u_xlat16;
float u_xlat22;
bool u_xlatb22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat14.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat14.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat14.xy;
    u_xlat14.xy = abs(u_xlat14.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat14.xy = u_xlat2.ww / u_xlat14.xy;
    u_xlat22 = dot(u_xlat14.xy, u_xlat14.xy);
    u_xlat22 = inversesqrt(u_xlat22);
    u_xlat2.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat9.x = _Sharpness + 1.0;
    u_xlat2.x = u_xlat9.x * u_xlat2.x;
    u_xlat9.x = u_xlat22 * u_xlat2.x;
    u_xlat16 = (-_PerspectiveFilter) + 1.0;
    u_xlat16 = u_xlat16 * abs(u_xlat9.x);
    u_xlat22 = u_xlat22 * u_xlat2.x + (-u_xlat16);
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat3.xyz = u_xlat2.xxx * u_xlat3.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat6.xyz = u_xlat1.xyz * u_xlat2.xxx;
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat6.xyz);
    u_xlat22 = abs(u_xlat2.x) * u_xlat22 + u_xlat16;
    u_xlatb2.x = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat9.x = (u_xlatb2.x) ? u_xlat22 : u_xlat9.x;
    u_xlatb22 = 0.0>=in_TEXCOORD0.w;
    u_xlat22 = u_xlatb22 ? 1.0 : float(0.0);
    u_xlat2.x = (-_WeightNormal) + _WeightBold;
    u_xlat22 = u_xlat22 * u_xlat2.x + _WeightNormal;
    u_xlat22 = u_xlat22 * 0.25 + _FaceDilate;
    u_xlat22 = u_xlat22 * _ScaleRatioA;
    u_xlat9.z = u_xlat22 * 0.5;
    vs_TEXCOORD1.yw = u_xlat9.xz;
    u_xlat2.x = 0.5 / u_xlat9.x;
    u_xlat9.x = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat9.x = (-_OutlineSoftness) * _ScaleRatioA + u_xlat9.x;
    u_xlat9.x = u_xlat9.x * 0.5 + (-u_xlat2.x);
    vs_TEXCOORD1.x = (-u_xlat22) * 0.5 + u_xlat9.x;
    u_xlat22 = (-u_xlat22) * 0.5 + 0.5;
    vs_TEXCOORD1.z = u_xlat2.x + u_xlat22;
    u_xlat2 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat2 = min(u_xlat2, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat2.xy);
    vs_TEXCOORD2.xy = (-u_xlat2.zw) + u_xlat0.xy;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat14.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = u_xlat1.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat1.xxx + u_xlat0.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat1.zzz + u_xlat0.xyz;
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
float u_xlat4;
mediump vec4 u_xlat16_4;
bool u_xlatb4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4 = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * vec3(u_xlat4);
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_3.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat16_3.xyz = u_xlat0.xyz * vec3(u_xlat4) + u_xlat16_2.xyz;
    u_xlat0.x = _OutlineSoftness * _ScaleRatioA;
    u_xlat5 = u_xlat0.x * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat0.x * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat5 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_6 = u_xlat16_3.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = vec4(u_xlat16_1) * u_xlat16_3;
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    u_xlatb4 = u_xlat16_6<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
bvec3 u_xlatb6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat9;
float u_xlat21;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat30;
uint u_xlatu30;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat2.wwww + u_xlat3;
    u_xlat3.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat3.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat3.xy;
    u_xlat3.xy = abs(u_xlat3.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat3.xy = u_xlat2.ww / u_xlat3.xy;
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = inversesqrt(u_xlat28);
    u_xlat21 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat30 = _Sharpness + 1.0;
    u_xlat21 = u_xlat30 * u_xlat21;
    u_xlat4.y = u_xlat28 * u_xlat21;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat4.y);
        u_xlat5.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat5.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat5.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat30 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat5.xyz = vec3(u_xlat30) * u_xlat5.xyz;
        u_xlat6.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat6.xyz;
        u_xlatu30 = gl_ViewID_OVR;
        u_xlat6.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu30)].xyz;
        u_xlat30 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat6.xyz = vec3(u_xlat30) * u_xlat6.xyz;
        u_xlat30 = dot(u_xlat5.xyz, u_xlat6.xyz);
        u_xlat28 = u_xlat28 * u_xlat21 + (-u_xlat27);
        u_xlat4.y = abs(u_xlat30) * u_xlat28 + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat4.w = u_xlat0.x * 0.5;
    u_xlat27 = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat28 = 0.5 / u_xlat4.y;
    u_xlat4.z = u_xlat27 + u_xlat28;
    u_xlat27 = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat27 = (-_OutlineSoftness) * _ScaleRatioA + u_xlat27;
    u_xlat27 = u_xlat27 * 0.5 + (-u_xlat28);
    u_xlat4.x = (-u_xlat0.x) * 0.5 + u_xlat27;
    u_xlat5 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat5 = min(u_xlat5, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    u_xlat16_7.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_8.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb6.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_7;
        hlslcc_movcTemp.x = (u_xlatb6.x) ? u_xlat16_7.x : u_xlat16_8.x;
        hlslcc_movcTemp.y = (u_xlatb6.y) ? u_xlat16_7.y : u_xlat16_8.y;
        hlslcc_movcTemp.z = (u_xlatb6.z) ? u_xlat16_7.z : u_xlat16_8.z;
        u_xlat16_7 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_7.xyz : in_COLOR0.xyz;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat5.xy);
    vs_TEXCOORD2.xy = (-u_xlat5.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat3.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat0.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    gl_Position = u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec4 u_xlat16_3;
float u_xlat4;
mediump vec4 u_xlat16_4;
bool u_xlatb4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4 = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * vec3(u_xlat4);
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_3.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat16_3.xyz = u_xlat0.xyz * vec3(u_xlat4) + u_xlat16_2.xyz;
    u_xlat0.x = _OutlineSoftness * _ScaleRatioA;
    u_xlat5 = u_xlat0.x * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat0.x * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat5 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_6 = u_xlat16_3.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = vec4(u_xlat16_1) * u_xlat16_3;
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    u_xlatb4 = u_xlat16_6<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
out highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
vec3 u_xlat9;
vec2 u_xlat14;
float u_xlat16;
float u_xlat22;
bool u_xlatb22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat14.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat14.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat14.xy;
    u_xlat14.xy = abs(u_xlat14.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat14.xy = u_xlat2.ww / u_xlat14.xy;
    u_xlat22 = dot(u_xlat14.xy, u_xlat14.xy);
    u_xlat22 = inversesqrt(u_xlat22);
    u_xlat2.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat9.x = _Sharpness + 1.0;
    u_xlat2.x = u_xlat9.x * u_xlat2.x;
    u_xlat9.x = u_xlat22 * u_xlat2.x;
    u_xlat16 = (-_PerspectiveFilter) + 1.0;
    u_xlat16 = u_xlat16 * abs(u_xlat9.x);
    u_xlat22 = u_xlat22 * u_xlat2.x + (-u_xlat16);
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat3.xyz = u_xlat2.xxx * u_xlat3.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat6.xyz = u_xlat1.xyz * u_xlat2.xxx;
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat6.xyz);
    u_xlat22 = abs(u_xlat2.x) * u_xlat22 + u_xlat16;
    u_xlatb2.x = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat9.x = (u_xlatb2.x) ? u_xlat22 : u_xlat9.x;
    u_xlatb22 = 0.0>=in_TEXCOORD0.w;
    u_xlat22 = u_xlatb22 ? 1.0 : float(0.0);
    u_xlat2.x = (-_WeightNormal) + _WeightBold;
    u_xlat22 = u_xlat22 * u_xlat2.x + _WeightNormal;
    u_xlat22 = u_xlat22 * 0.25 + _FaceDilate;
    u_xlat22 = u_xlat22 * _ScaleRatioA;
    u_xlat9.z = u_xlat22 * 0.5;
    vs_TEXCOORD1.yw = u_xlat9.xz;
    u_xlat2.x = 0.5 / u_xlat9.x;
    u_xlat9.x = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat9.x = (-_OutlineSoftness) * _ScaleRatioA + u_xlat9.x;
    u_xlat9.x = u_xlat9.x * 0.5 + (-u_xlat2.x);
    vs_TEXCOORD1.x = (-u_xlat22) * 0.5 + u_xlat9.x;
    u_xlat22 = (-u_xlat22) * 0.5 + 0.5;
    vs_TEXCOORD1.z = u_xlat2.x + u_xlat22;
    u_xlat2 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat2 = min(u_xlat2, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat2.xy);
    vs_TEXCOORD2.xy = (-u_xlat2.zw) + u_xlat0.xy;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat14.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = u_xlat1.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat1.xxx + u_xlat0.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat1.zzz + u_xlat0.xyz;
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump vec4 u_xlat16_4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
float u_xlat9;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4.x = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * u_xlat4.xxx;
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4.x);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_0.xyz = u_xlat0.xyz * u_xlat4.xxx + u_xlat16_2.xyz;
    u_xlat16_0.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat4.x = _OutlineSoftness * _ScaleRatioA;
    u_xlat9 = u_xlat4.x * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat4.x * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat9 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat4.y * u_xlat4.x;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
"// 6445 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
out highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
bvec3 u_xlatb6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat9;
float u_xlat21;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat30;
uint u_xlatu30;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat2.wwww + u_xlat3;
    u_xlat3.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat3.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat3.xy;
    u_xlat3.xy = abs(u_xlat3.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat3.xy = u_xlat2.ww / u_xlat3.xy;
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = inversesqrt(u_xlat28);
    u_xlat21 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat30 = _Sharpness + 1.0;
    u_xlat21 = u_xlat30 * u_xlat21;
    u_xlat4.y = u_xlat28 * u_xlat21;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat4.y);
        u_xlat5.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat5.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat5.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat30 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat5.xyz = vec3(u_xlat30) * u_xlat5.xyz;
        u_xlat6.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat6.xyz;
        u_xlatu30 = gl_ViewID_OVR;
        u_xlat6.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu30)].xyz;
        u_xlat30 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat6.xyz = vec3(u_xlat30) * u_xlat6.xyz;
        u_xlat30 = dot(u_xlat5.xyz, u_xlat6.xyz);
        u_xlat28 = u_xlat28 * u_xlat21 + (-u_xlat27);
        u_xlat4.y = abs(u_xlat30) * u_xlat28 + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat4.w = u_xlat0.x * 0.5;
    u_xlat27 = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat28 = 0.5 / u_xlat4.y;
    u_xlat4.z = u_xlat27 + u_xlat28;
    u_xlat27 = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat27 = (-_OutlineSoftness) * _ScaleRatioA + u_xlat27;
    u_xlat27 = u_xlat27 * 0.5 + (-u_xlat28);
    u_xlat4.x = (-u_xlat0.x) * 0.5 + u_xlat27;
    u_xlat5 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat5 = min(u_xlat5, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    u_xlat16_7.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_8.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb6.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_7;
        hlslcc_movcTemp.x = (u_xlatb6.x) ? u_xlat16_7.x : u_xlat16_8.x;
        hlslcc_movcTemp.y = (u_xlatb6.y) ? u_xlat16_7.y : u_xlat16_8.y;
        hlslcc_movcTemp.z = (u_xlatb6.z) ? u_xlat16_7.z : u_xlat16_8.z;
        u_xlat16_7 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_7.xyz : in_COLOR0.xyz;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat5.xy);
    vs_TEXCOORD2.xy = (-u_xlat5.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat3.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat0.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    gl_Position = u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump vec4 u_xlat16_4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
float u_xlat9;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4.x = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * u_xlat4.xxx;
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4.x);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_0.xyz = u_xlat0.xyz * u_xlat4.xxx + u_xlat16_2.xyz;
    u_xlat16_0.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat4.x = _OutlineSoftness * _ScaleRatioA;
    u_xlat9 = u_xlat4.x * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat4.x * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat9 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat4.y * u_xlat4.x;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" }
"// 6840 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec3 _WorldSpaceCameraPos;
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4glstate_matrix_projection[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
out highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec3 u_xlatb2;
vec4 u_xlat3;
mediump vec3 u_xlat16_4;
mediump vec3 u_xlat16_5;
vec3 u_xlat6;
vec3 u_xlat9;
vec2 u_xlat14;
float u_xlat16;
float u_xlat22;
bool u_xlatb22;
void main()
{
    u_xlat0.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat1.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlat1.xyz = (-u_xlat1.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_MatrixVP[3] * u_xlat2.wwww + u_xlat3;
    gl_Position = u_xlat2;
    u_xlat16_4.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_4.xyz = in_COLOR0.xyz * u_xlat16_4.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlat16_5.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlatb2.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_4;
        hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16_5.x : u_xlat16_4.x;
        hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16_5.y : u_xlat16_4.y;
        hlslcc_movcTemp.z = (u_xlatb2.z) ? u_xlat16_5.z : u_xlat16_4.z;
        u_xlat16_4 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_4.xyz : in_COLOR0.xyz;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    u_xlat14.xy = _ScreenParams.yy * hlslcc_mtx4x4glstate_matrix_projection[1].xy;
    u_xlat14.xy = hlslcc_mtx4x4glstate_matrix_projection[0].xy * _ScreenParams.xx + u_xlat14.xy;
    u_xlat14.xy = abs(u_xlat14.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat14.xy = u_xlat2.ww / u_xlat14.xy;
    u_xlat22 = dot(u_xlat14.xy, u_xlat14.xy);
    u_xlat22 = inversesqrt(u_xlat22);
    u_xlat2.x = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat9.x = _Sharpness + 1.0;
    u_xlat2.x = u_xlat9.x * u_xlat2.x;
    u_xlat9.x = u_xlat22 * u_xlat2.x;
    u_xlat16 = (-_PerspectiveFilter) + 1.0;
    u_xlat16 = u_xlat16 * abs(u_xlat9.x);
    u_xlat22 = u_xlat22 * u_xlat2.x + (-u_xlat16);
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat3.xyz = u_xlat2.xxx * u_xlat3.xyz;
    u_xlat2.x = dot(u_xlat1.xyz, u_xlat1.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat6.xyz = u_xlat1.xyz * u_xlat2.xxx;
    u_xlat2.x = dot(u_xlat3.xyz, u_xlat6.xyz);
    u_xlat22 = abs(u_xlat2.x) * u_xlat22 + u_xlat16;
    u_xlatb2.x = hlslcc_mtx4x4glstate_matrix_projection[3].w==0.0;
    u_xlat9.x = (u_xlatb2.x) ? u_xlat22 : u_xlat9.x;
    u_xlatb22 = 0.0>=in_TEXCOORD0.w;
    u_xlat22 = u_xlatb22 ? 1.0 : float(0.0);
    u_xlat2.x = (-_WeightNormal) + _WeightBold;
    u_xlat22 = u_xlat22 * u_xlat2.x + _WeightNormal;
    u_xlat22 = u_xlat22 * 0.25 + _FaceDilate;
    u_xlat22 = u_xlat22 * _ScaleRatioA;
    u_xlat9.z = u_xlat22 * 0.5;
    vs_TEXCOORD1.yw = u_xlat9.xz;
    u_xlat2.x = 0.5 / u_xlat9.x;
    u_xlat9.x = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat9.x = (-_OutlineSoftness) * _ScaleRatioA + u_xlat9.x;
    u_xlat9.x = u_xlat9.x * 0.5 + (-u_xlat2.x);
    vs_TEXCOORD1.x = (-u_xlat22) * 0.5 + u_xlat9.x;
    u_xlat22 = (-u_xlat22) * 0.5 + 0.5;
    vs_TEXCOORD1.z = u_xlat2.x + u_xlat22;
    u_xlat2 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat2 = min(u_xlat2, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    u_xlat0.xy = u_xlat0.xy * vec2(2.0, 2.0) + (-u_xlat2.xy);
    vs_TEXCOORD2.xy = (-u_xlat2.zw) + u_xlat0.xy;
    u_xlat0.xy = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat0.xy = u_xlat0.xy * vec2(0.25, 0.25) + u_xlat14.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = u_xlat1.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat1.xxx + u_xlat0.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat1.zzz + u_xlat0.xyz;
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump vec4 u_xlat16_4;
bool u_xlatb4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
float u_xlat9;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4.x = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * u_xlat4.xxx;
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4.x);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_0.xyz = u_xlat0.xyz * u_xlat4.xxx + u_xlat16_2.xyz;
    u_xlat16_0.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat4.x = _OutlineSoftness * _ScaleRatioA;
    u_xlat9 = u_xlat4.x * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat4.x * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat9 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat4.y * u_xlat4.x;
    u_xlat16_6 = u_xlat16_0.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    u_xlatb4 = u_xlat16_6<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" }
"// 6616 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"#ifdef VERTEX
#version 300 es
#extension GL_OVR_multiview2 : require

#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _ScreenParams;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	float _FaceDilate;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineWidth;
uniform 	vec4 hlslcc_mtx4x4_EnvMatrix[4];
uniform 	float _WeightNormal;
uniform 	float _WeightBold;
uniform 	float _ScaleRatioA;
uniform 	float _VertexOffsetX;
uniform 	float _VertexOffsetY;
uniform 	vec4 _ClipRect;
uniform 	float _MaskSoftnessX;
uniform 	float _MaskSoftnessY;
uniform 	float _GradientScale;
uniform 	float _ScaleX;
uniform 	float _ScaleY;
uniform 	float _PerspectiveFilter;
uniform 	float _Sharpness;
uniform 	vec4 _FaceTex_ST;
uniform 	vec4 _OutlineTex_ST;
uniform 	float _UIMaskSoftnessX;
uniform 	float _UIMaskSoftnessY;
uniform 	int _UIVertexColorAlwaysGammaSpace;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixInvV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixVP[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraInvProjection[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoWorldToCamera[8];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoCameraToWorld[8];
	UNITY_UNIFORM vec3                unity_StereoWorldSpaceCameraPos[2];
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXunity_StereoScaleOffset[2];
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
};
#endif
layout(num_views = 2) in;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in mediump vec4 in_COLOR0;
in highp vec4 in_TEXCOORD0;
in highp vec2 in_TEXCOORD1;
flat out highp uint vs_BLENDINDICES0;
out mediump vec4 vs_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec4 vs_TEXCOORD1;
out highp vec4 vs_TEXCOORD2;
highp vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD5;
vec4 u_xlat0;
bool u_xlatb0;
vec4 u_xlat1;
vec4 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec4 u_xlat5;
vec3 u_xlat6;
bvec3 u_xlatb6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
vec2 u_xlat9;
float u_xlat21;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat30;
uint u_xlatu30;
void main()
{
    u_xlatb0 = 0.0>=in_TEXCOORD0.w;
    u_xlat0.x = u_xlatb0 ? 1.0 : float(0.0);
    u_xlat9.xy = in_POSITION0.xy + vec2(_VertexOffsetX, _VertexOffsetY);
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat9.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * u_xlat9.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat2 = u_xlat1 + hlslcc_mtx4x4unity_ObjectToWorld[3];
    u_xlat3 = u_xlat2.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat2.xxxx + u_xlat3;
    u_xlat3 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat2.zzzz + u_xlat3;
    u_xlat2 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)] * u_xlat2.wwww + u_xlat3;
    u_xlat3.xy = _ScreenParams.yy * hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 1)].xy;
    u_xlat3.xy = hlslcc_mtx4x4unity_StereoMatrixP[u_xlati27].xy * _ScreenParams.xx + u_xlat3.xy;
    u_xlat3.xy = abs(u_xlat3.xy) * vec2(_ScaleX, _ScaleY);
    u_xlat3.xy = u_xlat2.ww / u_xlat3.xy;
    u_xlat28 = dot(u_xlat3.xy, u_xlat3.xy);
    u_xlat28 = inversesqrt(u_xlat28);
    u_xlat21 = abs(in_TEXCOORD0.w) * _GradientScale;
    u_xlat30 = _Sharpness + 1.0;
    u_xlat21 = u_xlat30 * u_xlat21;
    u_xlat4.y = u_xlat28 * u_xlat21;
    u_xlatb27 = 0.0==hlslcc_mtx4x4unity_StereoMatrixP[(u_xlati27 + 3)].w;
    if(u_xlatb27){
        u_xlat27 = (-_PerspectiveFilter) + 1.0;
        u_xlat27 = u_xlat27 * abs(u_xlat4.y);
        u_xlat5.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
        u_xlat5.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
        u_xlat5.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
        u_xlat30 = dot(u_xlat5.xyz, u_xlat5.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat5.xyz = vec3(u_xlat30) * u_xlat5.xyz;
        u_xlat6.xyz = u_xlat9.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * u_xlat9.xxx + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat6.xyz;
        u_xlat6.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat6.xyz;
        u_xlatu30 = gl_ViewID_OVR;
        u_xlat6.xyz = (-u_xlat6.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu30)].xyz;
        u_xlat30 = dot(u_xlat6.xyz, u_xlat6.xyz);
        u_xlat30 = inversesqrt(u_xlat30);
        u_xlat6.xyz = vec3(u_xlat30) * u_xlat6.xyz;
        u_xlat30 = dot(u_xlat5.xyz, u_xlat6.xyz);
        u_xlat28 = u_xlat28 * u_xlat21 + (-u_xlat27);
        u_xlat4.y = abs(u_xlat30) * u_xlat28 + u_xlat27;
    }
    u_xlat27 = (-_WeightNormal) + _WeightBold;
    u_xlat0.x = u_xlat0.x * u_xlat27 + _WeightNormal;
    u_xlat0.x = u_xlat0.x * 0.25 + _FaceDilate;
    u_xlat0.x = u_xlat0.x * _ScaleRatioA;
    u_xlat4.w = u_xlat0.x * 0.5;
    u_xlat27 = (-u_xlat0.x) * 0.5 + 0.5;
    u_xlat28 = 0.5 / u_xlat4.y;
    u_xlat4.z = u_xlat27 + u_xlat28;
    u_xlat27 = (-_OutlineWidth) * _ScaleRatioA + 1.0;
    u_xlat27 = (-_OutlineSoftness) * _ScaleRatioA + u_xlat27;
    u_xlat27 = u_xlat27 * 0.5 + (-u_xlat28);
    u_xlat4.x = (-u_xlat0.x) * 0.5 + u_xlat27;
    u_xlat5 = max(_ClipRect, vec4(-2e+10, -2e+10, -2e+10, -2e+10));
    u_xlat5 = min(u_xlat5, vec4(2e+10, 2e+10, 2e+10, 2e+10));
    vs_TEXCOORD5.xy = in_TEXCOORD1.xy * _FaceTex_ST.xy + _FaceTex_ST.zw;
    vs_TEXCOORD5.zw = in_TEXCOORD1.xy * _OutlineTex_ST.xy + _OutlineTex_ST.zw;
    u_xlat16_7.xyz = in_COLOR0.xyz * vec3(0.0849710032, 0.0849710032, 0.0849710032) + vec3(-0.000163029006, -0.000163029006, -0.000163029006);
    u_xlat16_8.xyz = in_COLOR0.xyz * vec3(0.265884995, 0.265884995, 0.265884995) + vec3(0.736584008, 0.736584008, 0.736584008);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(-0.00980184041, -0.00980184041, -0.00980184041);
    u_xlat16_8.xyz = in_COLOR0.xyz * u_xlat16_8.xyz + vec3(0.00319697009, 0.00319697009, 0.00319697009);
    u_xlatb6.xyz = lessThan(in_COLOR0.xyzx, vec4(0.0725490004, 0.0725490004, 0.0725490004, 0.0)).xyz;
    {
        vec3 hlslcc_movcTemp = u_xlat16_7;
        hlslcc_movcTemp.x = (u_xlatb6.x) ? u_xlat16_7.x : u_xlat16_8.x;
        hlslcc_movcTemp.y = (u_xlatb6.y) ? u_xlat16_7.y : u_xlat16_8.y;
        hlslcc_movcTemp.z = (u_xlatb6.z) ? u_xlat16_7.z : u_xlat16_8.z;
        u_xlat16_7 = hlslcc_movcTemp;
    }
    vs_COLOR0.xyz = (int(_UIVertexColorAlwaysGammaSpace) != 0) ? u_xlat16_7.xyz : in_COLOR0.xyz;
    u_xlat0.xw = max(vec2(_MaskSoftnessX, _MaskSoftnessY), vec2(_UIMaskSoftnessX, _UIMaskSoftnessY));
    u_xlat9.xy = u_xlat9.xy * vec2(2.0, 2.0) + (-u_xlat5.xy);
    vs_TEXCOORD2.xy = (-u_xlat5.zw) + u_xlat9.xy;
    u_xlat0.xy = u_xlat0.xw * vec2(0.25, 0.25) + u_xlat3.xy;
    vs_TEXCOORD2.zw = vec2(0.25, 0.25) / u_xlat0.xy;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat1.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    u_xlat0.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4_EnvMatrix[1].xyz;
    u_xlat0.xyw = hlslcc_mtx4x4_EnvMatrix[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    vs_TEXCOORD3.xyz = hlslcc_mtx4x4_EnvMatrix[2].xyz * u_xlat0.zzz + u_xlat0.xyw;
    gl_Position = u_xlat2;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    vs_COLOR0.w = in_COLOR0.w;
    vs_TEXCOORD1 = u_xlat4;
    vs_TEXCOORD0.xy = in_TEXCOORD0.xy;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es

precision highp float;
precision highp int;
#define HLSLCC_ENABLE_UNIFORM_BUFFERS 1
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
#define UNITY_UNIFORM
#else
#define UNITY_UNIFORM uniform
#endif
#define UNITY_SUPPORTS_UNIFORM_LOCATION 1
#if UNITY_SUPPORTS_UNIFORM_LOCATION
#define UNITY_LOCATION(x) layout(location = x)
#define UNITY_BINDING(x) layout(binding = x, std140)
#else
#define UNITY_LOCATION(x)
#define UNITY_BINDING(x) layout(std140)
#endif
uniform 	vec4 _Time;
uniform 	float _FaceUVSpeedX;
uniform 	float _FaceUVSpeedY;
uniform 	mediump vec4 _FaceColor;
uniform 	float _OutlineSoftness;
uniform 	float _OutlineUVSpeedX;
uniform 	float _OutlineUVSpeedY;
uniform 	mediump vec4 _OutlineColor;
uniform 	float _OutlineWidth;
uniform 	float _ScaleRatioA;
uniform 	vec4 _ClipRect;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform mediump sampler2D _FaceTex;
UNITY_LOCATION(2) uniform mediump sampler2D _OutlineTex;
in mediump  vec4 vs_COLOR0;
in highp  vec2 vs_TEXCOORD0;
in highp  vec4 vs_TEXCOORD1;
in highp  vec4 vs_TEXCOORD2;
in highp  vec4 vs_TEXCOORD5;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
mediump float u_xlat16_1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
mediump vec3 u_xlat16_3;
vec2 u_xlat4;
mediump vec4 u_xlat16_4;
bool u_xlatb4;
float u_xlat5;
bool u_xlatb5;
mediump float u_xlat16_6;
float u_xlat9;
mediump float u_xlat16_11;
void main()
{
    u_xlat16_0.x = texture(_MainTex, vs_TEXCOORD0.xy).w;
    u_xlat5 = u_xlat16_0.x + (-vs_TEXCOORD1.x);
    u_xlat0.x = (-u_xlat16_0.x) + vs_TEXCOORD1.z;
    u_xlatb5 = u_xlat5<0.0;
    if(u_xlatb5){discard;}
    u_xlat5 = _OutlineWidth * _ScaleRatioA;
    u_xlat5 = u_xlat5 * vs_TEXCOORD1.y;
    u_xlat16_1 = min(u_xlat5, 1.0);
    u_xlat16_6 = u_xlat5 * 0.5;
    u_xlat16_1 = sqrt(u_xlat16_1);
    u_xlat16_11 = u_xlat0.x * vs_TEXCOORD1.y + u_xlat16_6;
    u_xlat16_11 = clamp(u_xlat16_11, 0.0, 1.0);
    u_xlat16_6 = u_xlat0.x * vs_TEXCOORD1.y + (-u_xlat16_6);
    u_xlat16_1 = u_xlat16_1 * u_xlat16_11;
    u_xlat0.xy = vec2(_OutlineUVSpeedX, _OutlineUVSpeedY) * _Time.yy + vs_TEXCOORD5.zw;
    u_xlat16_0 = texture(_OutlineTex, u_xlat0.xy);
    u_xlat2 = u_xlat16_0 * _OutlineColor;
    u_xlat16_3.xyz = vs_COLOR0.xyz * _FaceColor.xyz;
    u_xlat0.xy = vec2(_FaceUVSpeedX, _FaceUVSpeedY) * _Time.yy + vs_TEXCOORD5.xy;
    u_xlat16_4 = texture(_FaceTex, u_xlat0.xy);
    u_xlat0.xyz = u_xlat16_3.xyz * u_xlat16_4.xyz;
    u_xlat4.x = u_xlat16_4.w * _FaceColor.w;
    u_xlat16_3.xyz = u_xlat0.xyz * u_xlat4.xxx;
    u_xlat16_2.xyz = u_xlat2.xyz * u_xlat2.www + (-u_xlat16_3.xyz);
    u_xlat16_2.w = _OutlineColor.w * u_xlat16_0.w + (-u_xlat4.x);
    u_xlat16_2 = vec4(u_xlat16_1) * u_xlat16_2;
    u_xlat16_0.xyz = u_xlat0.xyz * u_xlat4.xxx + u_xlat16_2.xyz;
    u_xlat16_0.w = _FaceColor.w * u_xlat16_4.w + u_xlat16_2.w;
    u_xlat4.x = _OutlineSoftness * _ScaleRatioA;
    u_xlat9 = u_xlat4.x * vs_TEXCOORD1.y;
    u_xlat16_1 = u_xlat4.x * vs_TEXCOORD1.y + 1.0;
    u_xlat16_6 = u_xlat9 * 0.5 + u_xlat16_6;
    u_xlat16_1 = u_xlat16_6 / u_xlat16_1;
    u_xlat16_1 = clamp(u_xlat16_1, 0.0, 1.0);
    u_xlat16_1 = (-u_xlat16_1) + 1.0;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    u_xlat4.xy = (-_ClipRect.xy) + _ClipRect.zw;
    u_xlat4.xy = u_xlat4.xy + -abs(vs_TEXCOORD2.xy);
    u_xlat4.xy = u_xlat4.xy * vs_TEXCOORD2.zw;
    u_xlat4.xy = clamp(u_xlat4.xy, 0.0, 1.0);
    u_xlat16_1 = u_xlat4.y * u_xlat4.x;
    u_xlat16_6 = u_xlat16_0.w * u_xlat16_1 + -0.00100000005;
    u_xlat16_0 = u_xlat16_0 * vec4(u_xlat16_1);
    SV_Target0 = u_xlat16_0 * vs_COLOR0.wwww;
    u_xlatb4 = u_xlat16_6<0.0;
    if(u_xlatb4){discard;}
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" }
"// 7011 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_CLIP_RECT" }
"// 6729 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_CLIP_RECT" }
"// 7124 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 6841 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "STEREO_MULTIVIEW_ON" "UNITY_UI_ALPHACLIP" "UNITY_UI_CLIP_RECT" }
"// 7236 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
Fall back "TextMeshPro/Mobile/Distance Field"
CustomEditor "TMPro.EditorUtilities.TMP_SDFShaderGUI"
}