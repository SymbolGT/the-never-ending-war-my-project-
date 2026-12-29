//////////////////////////////////////////
//
// NOTE: This is *not* a valid shader file
//
///////////////////////////////////////////
Shader "Retro/PS1 Wet" {
Properties {

_MainTex ("Texture", 2D) = "white" { }

_Color ("Color", Color) = (1,1,1,1)

[Toggle] _VertexShade ("Use Vertex Shade", Float) = 0.0

_Fade ("Fade", Range(0, 1)) = 1.0

_Wet ("Wetness", Range(0, 1)) = 0.6000000238418579

_Shine ("Shine", Range(0, 1)) = 0.5

_Pool ("Pooling", Range(0, 0.3)) = 0.10000000149011612

}
SubShader {
 Tags { "QUEUE" = "Geometry" "RenderType" = "Opaque" }
 Pass {
  Tags { "LIGHTMODE" = "FORWARDBASE" "QUEUE" = "Geometry" "RenderType" = "Opaque" "SHADOWSUPPORT" = "true" }
  GpuProgramID 7590
Program "vp" {
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" }
"// 11186 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" }
"// 11701 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" }
"// 11186 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 11701 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" }
"// 11186 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"// 11701 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"// 11186 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 11701 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" }
"// 12211 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12572 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 12211 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12572 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"// 12211 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12572 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 12211 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12572 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "VERTEXLIGHT_ON" }
"// 11752 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12113 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"// 11752 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec3 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12113 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 12524 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12885 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 12524 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
ivec2 u_xlati0;
vec4 u_xlat1;
vec4 u_xlat2;
bvec2 u_xlatb2;
vec2 u_xlat3;
mediump vec3 u_xlat16_3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat16;
ivec2 u_xlati16;
bvec2 u_xlatb16;
float u_xlat24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat1.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat0.x = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat0.xy = vs_TEXCOORD4.xy / u_xlat0.xx;
    u_xlat0.xy = u_xlat0.xy * _ScreenParams.xy;
    u_xlatb16.x = _Fade<0.999000013;
    if(u_xlatb16.x){
        u_xlat16.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb2.xy = greaterThanEqual(u_xlat16.xyxx, (-u_xlat16.xyxx)).xy;
        u_xlat16.xy = fract(u_xlat16.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat16;
            hlslcc_movcTemp.x = (u_xlatb2.x) ? u_xlat16.x : (-u_xlat16.x);
            hlslcc_movcTemp.y = (u_xlatb2.y) ? u_xlat16.y : (-u_xlat16.y);
            u_xlat16 = hlslcc_movcTemp;
        }
        u_xlat16.xy = u_xlat16.xy * vec2(4.0, 4.0);
        u_xlati16.xy = ivec2(u_xlat16.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati16.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati16.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati16.x]);
        u_xlat16.x = dot(u_xlat2, ImmCB_0[u_xlati16.y]);
        u_xlat16.x = u_xlat16.x + 0.5;
        u_xlat16.x = (-u_xlat16.x) * 0.0625 + _Fade;
        u_xlatb16.x = u_xlat16.x<0.0;
        if(u_xlatb16.x){discard;}
    }
    u_xlatb16.x = 1.0<_RetroColorLevels;
    if(u_xlatb16.x){
        u_xlat0.xy = abs(u_xlat0.xy) * vec2(0.25, 0.25);
        u_xlatb16.xy = greaterThanEqual(u_xlat0.xyxy, (-u_xlat0.xyxy)).xy;
        u_xlat0.xy = fract(u_xlat0.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat0;
            hlslcc_movcTemp.x = (u_xlatb16.x) ? u_xlat0.x : (-u_xlat0.x);
            hlslcc_movcTemp.y = (u_xlatb16.y) ? u_xlat0.y : (-u_xlat0.y);
            u_xlat0 = hlslcc_movcTemp;
        }
        u_xlat0.xy = u_xlat0.xy * vec2(4.0, 4.0);
        u_xlati0.xy = ivec2(u_xlat0.xy);
        u_xlat2.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati0.x].yzw);
        u_xlat2.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati0.x]);
        u_xlat2.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati0.x]);
        u_xlat0.x = dot(u_xlat2, ImmCB_0[u_xlati0.y]);
        u_xlat0.x = u_xlat0.x + 0.5;
        u_xlat0.x = u_xlat0.x * 0.0625 + -0.5;
        u_xlat0.x = u_xlat0.x * _RetroDither;
        u_xlat0.xyz = u_xlat1.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + u_xlat0.xxx;
        u_xlat0.xyz = u_xlat0.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat0.xyz = floor(u_xlat0.xyz);
        u_xlat1.xyz = u_xlat0.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12885 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" }
"// 11394 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" }
"// 11923 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" }
"// 11394 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 11923 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" }
"// 11394 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "STEREO_MULTIVIEW_ON" }
"// 11923 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" }
"// 11394 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" }
"// 11923 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" }
"// 12413 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12788 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 12413 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12788 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" }
"// 12413 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12788 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec4 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec2 u_xlat3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec3 u_xlat7;
float u_xlat14;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    u_xlat0.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat7.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat0.x = sqrt(u_xlat0.x);
    u_xlat14 = u_xlat0.x / _DimRoomB.w;
    u_xlat0.x = max(u_xlat0.x, 0.00100000005);
    u_xlat0.x = u_xlat7.x / u_xlat0.x;
    u_xlat0.x = (-u_xlat0.x) * 2.0 + u_xlat16.x;
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat7.xy = vec2(u_xlat14) + vec2(-0.600000024, -0.949999988);
    u_xlat7.xy = u_xlat7.xy * vec2(5.00000048, 6.66666508);
    u_xlat7.xy = clamp(u_xlat7.xy, 0.0, 1.0);
    u_xlat2.xz = u_xlat7.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat7.xy = u_xlat7.xy * u_xlat7.xy;
    u_xlat7.xy = (-u_xlat2.xz) * u_xlat7.xy + vec2(1.0, 1.0);
    u_xlat0.x = u_xlat0.x * u_xlat7.y;
    u_xlat0.x = max(u_xlat0.x, u_xlat7.x);
    u_xlat0.x = u_xlat2.y * u_xlat0.x;
    u_xlat0.x = max(u_xlat0.x, u_xlat21);
    u_xlat0.x = (-_DimLevel) * u_xlat0.x + 1.0;
    u_xlat7.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat7.xyz = vec3(_VertexShade) * u_xlat7.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat0.xyz = u_xlat0.xxx * u_xlat7.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat2.xyz = u_xlat0.xyz * u_xlat2.xyz;
    vs_TEXCOORD2.xyz = u_xlat2.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_2 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_2);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_2);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_2);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat0.xyz * u_xlat16_5.xyz;
    u_xlat0.x = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat0.x * 0.5;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat1;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat1;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" }
"// 12413 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
vec3 u_xlat5;
vec2 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD7 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD8 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD9 = vec4(10.0, 10.0, 10.0, 10.0);
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "DIRLIGHTMAP_COMBINED" "FOG_EXP2" "LIGHTMAP_ON" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" }
"// 12788 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "VERTEXLIGHT_ON" }
"// 11960 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12335 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "VERTEXLIGHT_ON" }
"// 11960 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec3 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
float u_xlat27;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    u_xlat24 = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat2.xyz = vec3(u_xlat24) * vs_TEXCOORD10.xyz;
    u_xlat24 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat26 = (-u_xlat16_4.x) + _Pool;
    u_xlat26 = u_xlat26 + -0.0199999996;
    u_xlat26 = u_xlat26 * 18.1818161;
    u_xlat26 = clamp(u_xlat26, 0.0, 1.0);
    u_xlat3.x = u_xlat26 * -2.0 + 3.0;
    u_xlat26 = u_xlat26 * u_xlat26;
    u_xlat26 = u_xlat26 * u_xlat3.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat26 = u_xlat26 * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat3.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat3.x = inversesqrt(u_xlat3.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat3.xxx;
    u_xlat3.x = (-u_xlat24) * 0.379999995 + 1.0;
    u_xlat3.xyz = u_xlat1.xyz * u_xlat3.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat3.xyz;
    u_xlat27 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat6.xyz = vec3(u_xlat27) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat24 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat3.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 12335 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 12726 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 13101 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixInvV[4];
uniform 	vec4 hlslcc_mtx4x4unity_MatrixVP[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
in highp vec4 in_POSITION0;
in highp vec3 in_NORMAL0;
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
vec3 u_xlat0;
vec4 u_xlat1;
vec4 u_xlat2;
mediump vec4 u_xlat16_2;
vec3 u_xlat3;
mediump vec4 u_xlat16_3;
vec4 u_xlat4;
mediump vec3 u_xlat16_5;
mediump vec3 u_xlat16_6;
vec2 u_xlat16;
vec2 u_xlat17;
float u_xlat21;
bool u_xlatb21;
float u_xlat23;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_MatrixV[1].xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[0].xyz * u_xlat0.xxx + u_xlat1.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixV[2].xyz * u_xlat0.zzz + u_xlat1.xyz;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixV[3].xyz;
    u_xlat21 = max(abs(u_xlat1.z), 0.25);
    u_xlat21 = u_xlat21 * _RetroSnap;
    u_xlat1.xy = u_xlat1.xy / vec2(u_xlat21);
    u_xlat1.xy = roundEven(u_xlat1.xy);
    u_xlat1.xy = vec2(u_xlat21) * u_xlat1.xy;
    u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_MatrixInvV[1].xyz;
    u_xlat1.xyw = hlslcc_mtx4x4unity_MatrixInvV[0].xyz * u_xlat1.xxx + u_xlat2.xyz;
    u_xlat1.xyz = hlslcc_mtx4x4unity_MatrixInvV[2].xyz * u_xlat1.zzz + u_xlat1.xyw;
    u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_MatrixInvV[3].xyz;
    u_xlatb21 = 0.0<_RetroSnap;
    u_xlat0.xyz = (bool(u_xlatb21)) ? u_xlat1.xyz : u_xlat0.xyz;
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_MatrixVP[1];
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[0] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_MatrixVP[2] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_MatrixVP[3];
    gl_Position = u_xlat1;
    u_xlat21 = u_xlat1.z * unity_FogParams.x;
    u_xlat21 = u_xlat21 * (-u_xlat21);
    vs_TEXCOORD5 = exp2(u_xlat21);
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    vs_TEXCOORD1.z = u_xlat1.w;
    u_xlat2.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat16.xy = u_xlat0.yy + (-u_xlat2.xy);
    u_xlat2.xy = (-u_xlat2.xy) + _DimHeights.xz;
    u_xlat2.xy = vec2(1.0, 1.0) / u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat2.xy = clamp(u_xlat2.xy, 0.0, 1.0);
    u_xlat16.xy = u_xlat2.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat2.xy = u_xlat2.xy * u_xlat2.xy;
    u_xlat2.xy = u_xlat2.xy * u_xlat16.xy;
    u_xlat16.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat16.xy = u_xlat16.xy * vec2(2.5, 2.5);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.xy = u_xlat16.xy * u_xlat2.xy;
    u_xlat16.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat21 = dot(u_xlat16.xy, u_xlat16.xy);
    u_xlat21 = sqrt(u_xlat21);
    u_xlat3.x = u_xlat21 / _DimRoomA.w;
    u_xlat21 = max(u_xlat21, 0.00100000005);
    u_xlat3.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat3.xy = u_xlat3.xy * vec2(5.00000048, 6.66666508);
    u_xlat3.xy = clamp(u_xlat3.xy, 0.0, 1.0);
    u_xlat17.xy = u_xlat3.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat3.xy = u_xlat3.xy * u_xlat3.xy;
    u_xlat3.xy = (-u_xlat17.xy) * u_xlat3.xy + vec2(1.0, 1.0);
    u_xlat4.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat4.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat4.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat17.x = dot(u_xlat4.xyz, u_xlat4.xyz);
    u_xlat17.x = inversesqrt(u_xlat17.x);
    u_xlat4.xyz = u_xlat17.xxx * u_xlat4.xyz;
    u_xlat16.x = dot(u_xlat4.xz, u_xlat16.xy);
    u_xlat21 = u_xlat16.x / u_xlat21;
    u_xlat16.x = abs(u_xlat4.y) * 1.5 + 0.200000003;
    u_xlat21 = (-u_xlat21) * 2.0 + u_xlat16.x;
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat21 = u_xlat21 * u_xlat3.y;
    u_xlat21 = max(u_xlat21, u_xlat3.x);
    u_xlat21 = u_xlat2.x * u_xlat21;
    u_xlat2.xw = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat3.x = dot(u_xlat2.xw, u_xlat2.xw);
    u_xlat2.x = dot(u_xlat4.xz, u_xlat2.xw);
    u_xlat23 = sqrt(u_xlat3.x);
    u_xlat3.x = u_xlat23 / _DimRoomB.w;
    u_xlat23 = max(u_xlat23, 0.00100000005);
    u_xlat2.x = u_xlat2.x / u_xlat23;
    u_xlat2.x = (-u_xlat2.x) * 2.0 + u_xlat16.x;
    u_xlat2.x = clamp(u_xlat2.x, 0.0, 1.0);
    u_xlat16.xy = u_xlat3.xx + vec2(-0.600000024, -0.949999988);
    u_xlat16.xy = u_xlat16.xy * vec2(5.00000048, 6.66666508);
    u_xlat16.xy = clamp(u_xlat16.xy, 0.0, 1.0);
    u_xlat3.xy = u_xlat16.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat16.xy = u_xlat16.xy * u_xlat16.xy;
    u_xlat16.xy = (-u_xlat3.xy) * u_xlat16.xy + vec2(1.0, 1.0);
    u_xlat2.x = u_xlat2.x * u_xlat16.y;
    u_xlat2.x = max(u_xlat2.x, u_xlat16.x);
    u_xlat2.x = u_xlat2.y * u_xlat2.x;
    u_xlat21 = max(u_xlat21, u_xlat2.x);
    u_xlat21 = (-_DimLevel) * u_xlat21 + 1.0;
    u_xlat2.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat2.xyz = vec3(_VertexShade) * u_xlat2.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat2.xyz = vec3(u_xlat21) * u_xlat2.xyz;
    u_xlat21 = dot(u_xlat4.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat21 = clamp(u_xlat21, 0.0, 1.0);
    u_xlat3.xyz = vec3(u_xlat21) * _LightColor0.xyz;
    u_xlat3.xyz = u_xlat2.xyz * u_xlat3.xyz;
    vs_TEXCOORD2.xyz = u_xlat3.xyz;
    u_xlat16_5.x = u_xlat4.y * u_xlat4.y;
    u_xlat16_5.x = u_xlat4.x * u_xlat4.x + (-u_xlat16_5.x);
    u_xlat16_3 = u_xlat4.yzzx * u_xlat4.xyzz;
    u_xlat16_6.x = dot(unity_SHBr, u_xlat16_3);
    u_xlat16_6.y = dot(unity_SHBg, u_xlat16_3);
    u_xlat16_6.z = dot(unity_SHBb, u_xlat16_3);
    u_xlat16_5.xyz = unity_SHC.xyz * u_xlat16_5.xxx + u_xlat16_6.xyz;
    u_xlat4.w = 1.0;
    u_xlat16_6.x = dot(unity_SHAr, u_xlat4);
    u_xlat16_6.y = dot(unity_SHAg, u_xlat4);
    u_xlat16_6.z = dot(unity_SHAb, u_xlat4);
    vs_TEXCOORD10.xyz = u_xlat4.xyz;
    u_xlat16_5.xyz = u_xlat16_5.xyz + u_xlat16_6.xyz;
    vs_TEXCOORD3.xyz = u_xlat2.xyz * u_xlat16_5.xyz;
    u_xlat21 = u_xlat1.y * _ProjectionParams.x;
    u_xlat2.w = u_xlat21 * 0.5;
    u_xlat2.xz = u_xlat1.xw * vec2(0.5, 0.5);
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD4.xy = u_xlat2.zz + u_xlat2.xw;
    u_xlat1 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat1;
    u_xlat2 = u_xlat1.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat1.xxxx + u_xlat2;
    u_xlat2 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat1.zzzz + u_xlat2;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat1.wwww + u_xlat2;
    u_xlat1 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    u_xlat16_2 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_2 = sqrt(u_xlat16_2);
    vs_TEXCOORD7 = u_xlat1 * u_xlat16_2;
    u_xlat1 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_2 * u_xlat1;
    u_xlat1 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + _WorldSpaceCameraPos.xyz;
    vs_TEXCOORD9 = u_xlat16_2 * u_xlat1;
    vs_TEXCOORD10.w = in_COLOR0.w;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "VERTEXLIGHT_ON" }
"// 12726 bytes of SPIR-V for Vulkan, which is not text"
}
SubProgram "gles3 hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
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
uniform 	vec4 _ProjectionParams;
uniform 	mediump vec4 _WorldSpaceLightPos0;
uniform 	vec4 unity_4LightPosX0;
uniform 	vec4 unity_4LightPosY0;
uniform 	vec4 unity_4LightPosZ0;
uniform 	mediump vec4 unity_4LightAtten0;
uniform 	mediump vec4 unity_SHAr;
uniform 	mediump vec4 unity_SHAg;
uniform 	mediump vec4 unity_SHAb;
uniform 	mediump vec4 unity_SHBr;
uniform 	mediump vec4 unity_SHBg;
uniform 	mediump vec4 unity_SHBb;
uniform 	mediump vec4 unity_SHC;
uniform 	vec4 hlslcc_mtx4x4unity_WorldToShadow[16];
uniform 	vec4 hlslcc_mtx4x4unity_ObjectToWorld[4];
uniform 	vec4 hlslcc_mtx4x4unity_WorldToObject[4];
uniform 	vec4 unity_FogParams;
uniform 	mediump vec4 _LightColor0;
uniform 	float _RetroSnap;
uniform 	vec4 _MainTex_ST;
uniform 	float _VertexShade;
uniform 	vec4 _DimRoomA;
uniform 	vec4 _DimRoomB;
uniform 	vec4 _DimHeights;
uniform 	float _DimLevel;
#if HLSLCC_ENABLE_UNIFORM_BUFFERS
UNITY_BINDING(0) uniform UnityStereoGlobals {
#endif
	UNITY_UNIFORM vec4 Xhlslcc_UnusedXhlslcc_mtx4x4unity_StereoMatrixP[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixV[8];
	UNITY_UNIFORM vec4                hlslcc_mtx4x4unity_StereoMatrixInvV[8];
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
in highp vec2 in_TEXCOORD0;
in mediump vec4 in_COLOR0;
out highp vec2 vs_TEXCOORD0;
out highp float vs_TEXCOORD5;
out highp vec3 vs_TEXCOORD1;
out mediump vec3 vs_TEXCOORD2;
out mediump vec3 vs_TEXCOORD3;
out highp vec4 vs_TEXCOORD4;
out highp vec4 vs_TEXCOORD6;
out highp vec4 vs_TEXCOORD7;
out highp vec4 vs_TEXCOORD8;
out highp vec4 vs_TEXCOORD9;
out highp vec4 vs_TEXCOORD10;
out highp vec3 vs_TEXCOORD11;
flat out highp uint vs_BLENDINDICES0;
vec4 u_xlat0;
vec4 u_xlat1;
vec3 u_xlat2;
vec4 u_xlat3;
vec4 u_xlat4;
mediump vec4 u_xlat16_4;
vec3 u_xlat5;
vec4 u_xlat6;
mediump vec4 u_xlat16_6;
mediump vec3 u_xlat16_7;
mediump vec3 u_xlat16_8;
float u_xlat9;
vec2 u_xlat20;
vec2 u_xlat23;
float u_xlat27;
int u_xlati27;
uint u_xlatu27;
bool u_xlatb27;
float u_xlat28;
float u_xlat29;
float u_xlat31;
mediump float u_xlat16_34;
void main()
{
    u_xlat0.xyz = in_POSITION0.yyy * hlslcc_mtx4x4unity_ObjectToWorld[1].xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[0].xyz * in_POSITION0.xxx + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[2].xyz * in_POSITION0.zzz + u_xlat0.xyz;
    u_xlat0.xyz = hlslcc_mtx4x4unity_ObjectToWorld[3].xyz * in_POSITION0.www + u_xlat0.xyz;
    u_xlatb27 = 0.0<_RetroSnap;
    if(u_xlatb27){
        u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
        u_xlat1.xyz = u_xlat0.yyy * hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[u_xlati27].xyz * u_xlat0.xxx + u_xlat1.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 2)].xyz * u_xlat0.zzz + u_xlat1.xyz;
        u_xlat1.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixV[(u_xlati27 + 3)].xyz;
        u_xlat28 = max(abs(u_xlat1.z), 0.25);
        u_xlat28 = u_xlat28 * _RetroSnap;
        u_xlat1.xy = u_xlat1.xy / vec2(u_xlat28);
        u_xlat1.xy = roundEven(u_xlat1.xy);
        u_xlat1.xy = vec2(u_xlat28) * u_xlat1.xy;
        u_xlat2.xyz = u_xlat1.yyy * hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 1)].xyz;
        u_xlat1.xyw = hlslcc_mtx4x4unity_StereoMatrixInvV[u_xlati27].xyz * u_xlat1.xxx + u_xlat2.xyz;
        u_xlat1.xyz = hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 2)].xyz * u_xlat1.zzz + u_xlat1.xyw;
        u_xlat0.xyz = u_xlat1.xyz + hlslcc_mtx4x4unity_StereoMatrixInvV[(u_xlati27 + 3)].xyz;
    }
    u_xlati27 = int(int(gl_ViewID_OVR) << (2 & int(0x1F)));
    u_xlat1 = u_xlat0.yyyy * hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 1)];
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[u_xlati27] * u_xlat0.xxxx + u_xlat1;
    u_xlat1 = hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 2)] * u_xlat0.zzzz + u_xlat1;
    u_xlat1 = u_xlat1 + hlslcc_mtx4x4unity_StereoMatrixVP[(u_xlati27 + 3)];
    u_xlat2.xy = in_TEXCOORD0.xy * _MainTex_ST.xy + _MainTex_ST.zw;
    vs_TEXCOORD1.xy = u_xlat1.ww * u_xlat2.xy;
    u_xlat3.x = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[0].xyz);
    u_xlat3.y = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[1].xyz);
    u_xlat3.z = dot(in_NORMAL0.xyz, hlslcc_mtx4x4unity_WorldToObject[2].xyz);
    u_xlat27 = dot(u_xlat3.xyz, u_xlat3.xyz);
    u_xlat27 = inversesqrt(u_xlat27);
    u_xlat3.xyz = vec3(u_xlat27) * u_xlat3.xyz;
    u_xlat4.xyz = in_COLOR0.xyz + vec3(-1.0, -1.0, -1.0);
    u_xlat4.xyz = vec3(_VertexShade) * u_xlat4.xyz + vec3(1.0, 1.0, 1.0);
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomA.xz);
    u_xlat27 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat27 = sqrt(u_xlat27);
    u_xlat31 = u_xlat27 / _DimRoomA.w;
    u_xlat5.xy = _DimHeights.xz + vec2(-0.400000006, -0.400000006);
    u_xlat23.xy = (-u_xlat5.xy) + _DimHeights.xz;
    u_xlat5.xy = u_xlat0.yy + (-u_xlat5.xy);
    u_xlat23.xy = vec2(1.0, 1.0) / u_xlat23.xy;
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat5.xy = clamp(u_xlat5.xy, 0.0, 1.0);
    u_xlat23.xy = u_xlat5.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xy = u_xlat5.xy * u_xlat5.xy;
    u_xlat5.xy = u_xlat5.xy * u_xlat23.xy;
    u_xlat23.xy = u_xlat0.yy + (-_DimHeights.yw);
    u_xlat23.xy = u_xlat23.xy * vec2(2.5, 2.5);
    u_xlat23.xy = clamp(u_xlat23.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat23.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat23.xy = u_xlat23.xy * u_xlat23.xy;
    u_xlat23.xy = (-u_xlat6.xy) * u_xlat23.xy + vec2(1.0, 1.0);
    u_xlat5.xy = u_xlat23.xy * u_xlat5.xy;
    u_xlat23.x = abs(u_xlat3.y) * 1.5 + 0.200000003;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat27 = max(u_xlat27, 0.00100000005);
    u_xlat27 = u_xlat20.x / u_xlat27;
    u_xlat27 = (-u_xlat27) * 2.0 + u_xlat23.x;
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat20.xy = vec2(u_xlat31) + vec2(-0.600000024, -0.949999988);
    u_xlat20.xy = u_xlat20.xy * vec2(5.00000048, 6.66666508);
    u_xlat20.xy = clamp(u_xlat20.xy, 0.0, 1.0);
    u_xlat6.xy = u_xlat20.xy * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat20.xy = u_xlat20.xy * u_xlat20.xy;
    u_xlat20.xy = (-u_xlat6.xy) * u_xlat20.xy + vec2(1.0, 1.0);
    u_xlat27 = u_xlat27 * u_xlat20.y;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = u_xlat5.x * u_xlat27;
    u_xlat20.xy = u_xlat0.xz + (-_DimRoomB.xz);
    u_xlat31 = dot(u_xlat20.xy, u_xlat20.xy);
    u_xlat31 = sqrt(u_xlat31);
    u_xlat5.x = u_xlat31 / _DimRoomB.w;
    u_xlat20.x = dot(u_xlat3.xz, u_xlat20.xy);
    u_xlat29 = max(u_xlat31, 0.00100000005);
    u_xlat20.x = u_xlat20.x / u_xlat29;
    u_xlat20.x = (-u_xlat20.x) * 2.0 + u_xlat23.x;
    u_xlat20.x = clamp(u_xlat20.x, 0.0, 1.0);
    u_xlat5.xz = u_xlat5.xx + vec2(-0.600000024, -0.949999988);
    u_xlat5.xz = u_xlat5.xz * vec2(5.00000048, 6.66666508);
    u_xlat5.xz = clamp(u_xlat5.xz, 0.0, 1.0);
    u_xlat6.xy = u_xlat5.xz * vec2(-2.0, -2.0) + vec2(3.0, 3.0);
    u_xlat5.xz = u_xlat5.xz * u_xlat5.xz;
    u_xlat5.xz = (-u_xlat6.xy) * u_xlat5.xz + vec2(1.0, 1.0);
    u_xlat20.x = u_xlat20.x * u_xlat5.z;
    u_xlat20.x = max(u_xlat20.x, u_xlat5.x);
    u_xlat20.x = u_xlat5.y * u_xlat20.x;
    u_xlat27 = max(u_xlat27, u_xlat20.x);
    u_xlat27 = (-_DimLevel) * u_xlat27 + 1.0;
    u_xlat4.xyz = vec3(u_xlat27) * u_xlat4.xyz;
    u_xlat27 = dot(u_xlat3.xyz, _WorldSpaceLightPos0.xyz);
    u_xlat27 = clamp(u_xlat27, 0.0, 1.0);
    u_xlat5.xyz = vec3(u_xlat27) * _LightColor0.xyz;
    u_xlat5.xyz = u_xlat4.xyz * u_xlat5.xyz;
    u_xlat3.w = 1.0;
    u_xlat16_7.x = dot(unity_SHAr, u_xlat3);
    u_xlat16_7.y = dot(unity_SHAg, u_xlat3);
    u_xlat16_7.z = dot(unity_SHAb, u_xlat3);
    u_xlat16_6 = u_xlat3.yzzx * u_xlat3.xyzz;
    u_xlat16_8.x = dot(unity_SHBr, u_xlat16_6);
    u_xlat16_8.y = dot(unity_SHBg, u_xlat16_6);
    u_xlat16_8.z = dot(unity_SHBb, u_xlat16_6);
    u_xlat16_34 = u_xlat3.y * u_xlat3.y;
    u_xlat16_34 = u_xlat3.x * u_xlat3.x + (-u_xlat16_34);
    u_xlat16_8.xyz = unity_SHC.xyz * vec3(u_xlat16_34) + u_xlat16_8.xyz;
    u_xlat16_7.xyz = u_xlat16_7.xyz + u_xlat16_8.xyz;
    vs_TEXCOORD3.xyz = u_xlat4.xyz * u_xlat16_7.xyz;
    u_xlatu27 = gl_ViewID_OVR;
    vs_TEXCOORD11.xyz = (-u_xlat0.xyz) + unity_StereoWorldSpaceCameraPos[int(u_xlatu27)].xyz;
    u_xlat16_4 = unity_4LightAtten0 * vec4(0.0399999991, 0.0399999991, 0.0399999991, 0.0399999991);
    u_xlat16_4 = sqrt(u_xlat16_4);
    u_xlat6 = (-u_xlat0.xxxx) + unity_4LightPosX0;
    vs_TEXCOORD7 = u_xlat16_4 * u_xlat6;
    u_xlat6 = (-u_xlat0.yyyy) + unity_4LightPosY0;
    vs_TEXCOORD8 = u_xlat16_4 * u_xlat6;
    u_xlat0 = (-u_xlat0.zzzz) + unity_4LightPosZ0;
    vs_TEXCOORD9 = u_xlat16_4 * u_xlat0;
    u_xlat0.xz = u_xlat1.xw * vec2(0.5, 0.5);
    u_xlat9 = u_xlat1.y * _ProjectionParams.x;
    u_xlat0.w = u_xlat9 * 0.5;
    vs_TEXCOORD4.xy = u_xlat0.zz + u_xlat0.xw;
    u_xlat0 = in_POSITION0.yyyy * hlslcc_mtx4x4unity_ObjectToWorld[1];
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[0] * in_POSITION0.xxxx + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[2] * in_POSITION0.zzzz + u_xlat0;
    u_xlat0 = hlslcc_mtx4x4unity_ObjectToWorld[3] * in_POSITION0.wwww + u_xlat0;
    u_xlat4 = u_xlat0.yyyy * hlslcc_mtx4x4unity_WorldToShadow[1];
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[0] * u_xlat0.xxxx + u_xlat4;
    u_xlat4 = hlslcc_mtx4x4unity_WorldToShadow[2] * u_xlat0.zzzz + u_xlat4;
    vs_TEXCOORD6 = hlslcc_mtx4x4unity_WorldToShadow[3] * u_xlat0.wwww + u_xlat4;
    u_xlat0.x = u_xlat1.z * unity_FogParams.x;
    u_xlat0.x = u_xlat0.x * (-u_xlat0.x);
    vs_TEXCOORD5 = exp2(u_xlat0.x);
    gl_Position = u_xlat1;
    vs_TEXCOORD1.z = u_xlat1.w;
    vs_TEXCOORD0.xy = u_xlat2.xy;
    vs_TEXCOORD2.xyz = u_xlat5.xyz;
    vs_TEXCOORD4.zw = u_xlat1.zw;
    vs_TEXCOORD10.xyz = u_xlat3.xyz;
    vs_TEXCOORD10.w = in_COLOR0.w;
    vs_BLENDINDICES0 = gl_ViewID_OVR;
    return;
}

#endif
#ifdef FRAGMENT
#version 300 es
#ifdef GL_EXT_shader_texture_lod
#extension GL_EXT_shader_texture_lod : enable
#endif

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
vec4 ImmCB_0[4];
uniform 	vec4 _ScreenParams;
uniform 	mediump vec4 unity_LightColor[8];
uniform 	vec4 _LightShadowData;
uniform 	mediump vec4 unity_FogColor;
uniform 	float _RetroAffine;
uniform 	float _RetroColorLevels;
uniform 	float _RetroDither;
uniform 	mediump vec4 _Color;
uniform 	float _Fade;
uniform 	float _Wet;
uniform 	float _Shine;
uniform 	float _Pool;
UNITY_LOCATION(0) uniform mediump sampler2D _MainTex;
UNITY_LOCATION(1) uniform highp sampler2D _ShadowMapTexture;
UNITY_LOCATION(2) uniform highp sampler2DShadow hlslcc_zcmp_ShadowMapTexture;
in highp  vec2 vs_TEXCOORD0;
in highp  float vs_TEXCOORD5;
in highp  vec3 vs_TEXCOORD1;
in mediump  vec3 vs_TEXCOORD2;
in mediump  vec3 vs_TEXCOORD3;
in highp  vec4 vs_TEXCOORD4;
in highp  vec4 vs_TEXCOORD6;
in highp  vec4 vs_TEXCOORD7;
in highp  vec4 vs_TEXCOORD8;
in highp  vec4 vs_TEXCOORD9;
in highp  vec4 vs_TEXCOORD10;
in highp  vec3 vs_TEXCOORD11;
layout(location = 0) out mediump vec4 SV_Target0;
vec3 u_xlat0;
mediump vec4 u_xlat16_0;
vec4 u_xlat1;
vec3 u_xlat2;
ivec2 u_xlati2;
vec4 u_xlat3;
mediump vec3 u_xlat16_3;
bvec2 u_xlatb3;
mediump vec3 u_xlat16_4;
vec4 u_xlat5;
vec4 u_xlat6;
vec4 u_xlat7;
vec3 u_xlat8;
vec3 u_xlat11;
vec2 u_xlat18;
ivec2 u_xlati18;
bvec2 u_xlatb18;
float u_xlat24;
bool u_xlatb24;
float u_xlat26;
void main()
{
ImmCB_0[0] = vec4(1.0,0.0,0.0,0.0);
ImmCB_0[1] = vec4(0.0,1.0,0.0,0.0);
ImmCB_0[2] = vec4(0.0,0.0,1.0,0.0);
ImmCB_0[3] = vec4(0.0,0.0,0.0,1.0);
    u_xlat0.xy = vs_TEXCOORD1.xy / vs_TEXCOORD1.zz;
    u_xlat0.xy = u_xlat0.xy + (-vs_TEXCOORD0.xy);
    u_xlat0.xy = vec2(vec2(_RetroAffine, _RetroAffine)) * u_xlat0.xy + vs_TEXCOORD0.xy;
    u_xlat16_0 = texture(_MainTex, u_xlat0.xy);
    u_xlat1 = u_xlat16_0 * _Color;
    vec3 txVec0 = vec3(vs_TEXCOORD6.xy,vs_TEXCOORD6.z);
    u_xlat24 = textureLod(hlslcc_zcmp_ShadowMapTexture, txVec0, 0.0);
    u_xlat2.x = (-_LightShadowData.x) + 1.0;
    u_xlat24 = u_xlat24 * u_xlat2.x + _LightShadowData.x;
    u_xlat2.x = dot(vs_TEXCOORD10.xyz, vs_TEXCOORD10.xyz);
    u_xlat2.x = inversesqrt(u_xlat2.x);
    u_xlat2.xyz = u_xlat2.xxx * vs_TEXCOORD10.xyz;
    u_xlat26 = vs_TEXCOORD10.w * _Wet;
    u_xlat3.xy = vs_TEXCOORD0.xy * vec2(0.230000004, 0.230000004) + vec2(0.310000002, 0.310000002);
    u_xlat16_3.xyz = texture(_MainTex, u_xlat3.xy).xyz;
    u_xlat16_4.x = dot(u_xlat16_3.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat3.x = (-u_xlat16_4.x) + _Pool;
    u_xlat3.x = u_xlat3.x + -0.0199999996;
    u_xlat3.x = u_xlat3.x * 18.1818161;
    u_xlat3.x = clamp(u_xlat3.x, 0.0, 1.0);
    u_xlat11.x = u_xlat3.x * -2.0 + 3.0;
    u_xlat3.x = u_xlat3.x * u_xlat3.x;
    u_xlat3.x = u_xlat3.x * u_xlat11.x;
    u_xlat16_4.x = dot(u_xlat1.xyz, vec3(0.0396819152, 0.45802179, 0.00609653955));
    u_xlat16_4.x = (-u_xlat16_4.x) * 4.0 + 1.39999998;
    u_xlat16_4.x = clamp(u_xlat16_4.x, 0.0, 1.0);
    u_xlat3.x = u_xlat3.x * u_xlat16_4.x;
    u_xlat16_4.xyz = u_xlat16_0.xyz * _Color.xyz + (-u_xlat1.yzx);
    u_xlat0.xyz = u_xlat16_4.xyz * vec3(4.0, 4.0, 4.0) + u_xlat2.xyz;
    u_xlat11.x = dot(u_xlat0.xyz, u_xlat0.xyz);
    u_xlat11.x = inversesqrt(u_xlat11.x);
    u_xlat0.xyz = u_xlat0.xyz * u_xlat11.xxx;
    u_xlat11.x = (-u_xlat26) * 0.379999995 + 1.0;
    u_xlat11.xyz = u_xlat1.xyz * u_xlat11.xxx;
    u_xlat16_4.xyz = vs_TEXCOORD2.xyz * vec3(u_xlat24) + vs_TEXCOORD3.xyz;
    u_xlat5 = vs_TEXCOORD8 * vs_TEXCOORD8;
    u_xlat5 = vs_TEXCOORD7 * vs_TEXCOORD7 + u_xlat5;
    u_xlat5 = vs_TEXCOORD9 * vs_TEXCOORD9 + u_xlat5;
    u_xlat5 = max(u_xlat5, vec4(9.99999997e-07, 9.99999997e-07, 9.99999997e-07, 9.99999997e-07));
    u_xlat6 = u_xlat2.yyyy * vs_TEXCOORD8;
    u_xlat6 = vs_TEXCOORD7 * u_xlat2.xxxx + u_xlat6;
    u_xlat6 = vs_TEXCOORD9 * u_xlat2.zzzz + u_xlat6;
    u_xlat7 = inversesqrt(u_xlat5);
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat6 = max(u_xlat6, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat6 = u_xlat6 * vec4(0.600000024, 0.600000024, 0.600000024, 0.600000024) + vec4(0.400000006, 0.400000006, 0.400000006, 0.400000006);
    u_xlat7 = (-u_xlat5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat7 = max(u_xlat7, vec4(0.0, 0.0, 0.0, 0.0));
    u_xlat7 = u_xlat7 * u_xlat7;
    u_xlat6 = u_xlat6 * u_xlat7;
    u_xlat5 = u_xlat5 * vec4(12.5, 12.5, 12.5, 12.5) + vec4(1.0, 1.0, 1.0, 1.0);
    u_xlat5 = u_xlat6 / u_xlat5;
    u_xlat2.xyz = u_xlat5.yyy * unity_LightColor[1].xyz;
    u_xlat2.xyz = unity_LightColor[0].xyz * u_xlat5.xxx + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[2].xyz * u_xlat5.zzz + u_xlat2.xyz;
    u_xlat2.xyz = unity_LightColor[3].xyz * u_xlat5.www + u_xlat2.xyz;
    u_xlat2.xyz = u_xlat2.xyz + u_xlat16_4.xyz;
    u_xlat5.xyz = u_xlat2.xyz * u_xlat11.xyz;
    u_xlat24 = dot(vs_TEXCOORD11.xyz, vs_TEXCOORD11.xyz);
    u_xlat24 = inversesqrt(u_xlat24);
    u_xlat6.xyz = vec3(u_xlat24) * vs_TEXCOORD11.xyz;
    u_xlat0.x = dot(u_xlat6.xyz, u_xlat0.xyz);
    u_xlat0.x = clamp(u_xlat0.x, 0.0, 1.0);
    u_xlat0.x = (-u_xlat0.x) + 1.0;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * 0.959999979 + 0.0399999991;
    u_xlat0.x = u_xlat3.x * u_xlat0.x;
    u_xlat0.x = u_xlat26 * u_xlat0.x;
    u_xlat0.x = u_xlat0.x * _Shine;
    u_xlat0.x = min(u_xlat0.x, 0.600000024);
    u_xlat8.xyz = (-u_xlat11.xyz) * u_xlat2.xyz + unity_FogColor.xyz;
    u_xlat0.xyz = u_xlat0.xxx * u_xlat8.xyz + u_xlat5.xyz;
    u_xlat24 = max(vs_TEXCOORD4.w, 9.99999975e-05);
    u_xlat2.xy = vs_TEXCOORD4.xy / vec2(u_xlat24);
    u_xlat2.xy = u_xlat2.xy * _ScreenParams.xy;
    u_xlatb24 = _Fade<0.999000013;
    if(u_xlatb24){
        u_xlat18.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb3.xy = greaterThanEqual(u_xlat18.xyxx, (-u_xlat18.xyxx)).xy;
        u_xlat18.xy = fract(u_xlat18.xy);
        {
            vec2 hlslcc_movcTemp = u_xlat18;
            hlslcc_movcTemp.x = (u_xlatb3.x) ? u_xlat18.x : (-u_xlat18.x);
            hlslcc_movcTemp.y = (u_xlatb3.y) ? u_xlat18.y : (-u_xlat18.y);
            u_xlat18 = hlslcc_movcTemp;
        }
        u_xlat18.xy = u_xlat18.xy * vec2(4.0, 4.0);
        u_xlati18.xy = ivec2(u_xlat18.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati18.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati18.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati18.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati18.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = (-u_xlat24) * 0.0625 + _Fade;
        u_xlatb24 = u_xlat24<0.0;
        if(u_xlatb24){discard;}
    }
    u_xlatb24 = 1.0<_RetroColorLevels;
    if(u_xlatb24){
        u_xlat2.xy = abs(u_xlat2.xy) * vec2(0.25, 0.25);
        u_xlatb18.xy = greaterThanEqual(u_xlat2.xyxy, (-u_xlat2.xyxy)).xy;
        u_xlat2.xy = fract(u_xlat2.xy);
        {
            vec3 hlslcc_movcTemp = u_xlat2;
            hlslcc_movcTemp.x = (u_xlatb18.x) ? u_xlat2.x : (-u_xlat2.x);
            hlslcc_movcTemp.y = (u_xlatb18.y) ? u_xlat2.y : (-u_xlat2.y);
            u_xlat2 = hlslcc_movcTemp;
        }
        u_xlat2.xy = u_xlat2.xy * vec2(4.0, 4.0);
        u_xlati2.xy = ivec2(u_xlat2.xy);
        u_xlat3.x = dot(vec3(12.0, 3.0, 15.0), ImmCB_0[u_xlati2.x].yzw);
        u_xlat3.y = dot(vec4(8.0, 4.0, 11.0, 7.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.z = dot(vec4(2.0, 14.0, 1.0, 13.0), ImmCB_0[u_xlati2.x]);
        u_xlat3.w = dot(vec4(10.0, 6.0, 9.0, 5.0), ImmCB_0[u_xlati2.x]);
        u_xlat24 = dot(u_xlat3, ImmCB_0[u_xlati2.y]);
        u_xlat24 = u_xlat24 + 0.5;
        u_xlat24 = u_xlat24 * 0.0625 + -0.5;
        u_xlat24 = u_xlat24 * _RetroDither;
        u_xlat2.xyz = u_xlat0.xyz * vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels)) + vec3(u_xlat24);
        u_xlat2.xyz = u_xlat2.xyz + vec3(0.5, 0.5, 0.5);
        u_xlat2.xyz = floor(u_xlat2.xyz);
        u_xlat0.xyz = u_xlat2.xyz / vec3(vec3(_RetroColorLevels, _RetroColorLevels, _RetroColorLevels));
    }
    u_xlat24 = vs_TEXCOORD5;
    u_xlat24 = clamp(u_xlat24, 0.0, 1.0);
    u_xlat0.xyz = u_xlat0.xyz + (-unity_FogColor.xyz);
    u_xlat1.xyz = vec3(u_xlat24) * u_xlat0.xyz + unity_FogColor.xyz;
    SV_Target0 = u_xlat1;
    return;
}

#endif
"
}
SubProgram "vulkan hw_tier00 hw_tier01 hw_tier02 " {
Keywords { "DIRECTIONAL" "FOG_EXP2" "LIGHTPROBE_SH" "SHADOWS_SCREEN" "STEREO_MULTIVIEW_ON" "VERTEXLIGHT_ON" }
"// 13101 bytes of SPIR-V for Vulkan, which is not text"
}
}
}
}
Fall back "VertexLit"
}